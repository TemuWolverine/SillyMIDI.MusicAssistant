using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace SillyMIDI.MusicAssistant.Generators;

/// <summary>
/// Generates matching <see cref="SillyMIDI.MusicAssistant.MusicAssistantClientRpc"/> extension methods
/// for every <c>[ToRpc]</c>-annotated WebSocket extension method.
/// Supports both typed <c>SendAsync&lt;TResponse&gt;(c, m, ...)</c> and void <c>SendCommandAsync(c, m, ...)</c>.
/// </summary>
[Generator]
public class WsToRpcSourceGenerator : IIncrementalGenerator
{
    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var methods = context.SyntaxProvider.CreateSyntaxProvider(
            predicate: static (node, _) => node is MethodDeclarationSyntax mds && mds.AttributeLists.Count > 0 && mds.ParameterList.Parameters.Count > 0,
            transform: static (ctx, _) => (MethodDeclarationSyntax)ctx.Node)
            .Where(static m => m is not null)
            .Collect();

        var compilationAndMethods = context.CompilationProvider.Combine(methods);

        context.RegisterSourceOutput(compilationAndMethods, static (spc, source) =>
        {
            var (compilation, methodDecls) = source;
            const string toRpcAttrFqn = "SillyMIDI.MusicAssistant.Generators.Attributes.ToRpcAttribute";
            var methodsByClass = new Dictionary<string, List<string>>(StringComparer.Ordinal);

            foreach (var methodDecl in methodDecls)
            {
                var model = compilation.GetSemanticModel(methodDecl.SyntaxTree);
                if (model.GetDeclaredSymbol(methodDecl) is not IMethodSymbol methodSymbol)
                    continue;

                if (!methodSymbol.GetAttributes().Any(ad => ad.AttributeClass?.ToDisplayString() == toRpcAttrFqn))
                    continue;

                if (methodSymbol.Parameters.Length == 0)
                    continue;

                var firstParam = methodSymbol.Parameters[0];
                bool hasThisSyntax = methodDecl.ParameterList.Parameters.Count > 0 &&
                                     methodDecl.ParameterList.Parameters[0].Modifiers.Any(m => m.IsKind(SyntaxKind.ThisKeyword));

                if (!methodSymbol.IsExtensionMethod && !hasThisSyntax)
                    continue;

                var receiverType = firstParam.Type.ToDisplayString();
                if (!receiverType.EndsWith("MusicAssistantClientWs", StringComparison.Ordinal))
                    continue;

                var invocations = methodDecl.DescendantNodes().OfType<InvocationExpressionSyntax>();
                InvocationExpressionSyntax? matchedInvocation = null;
                TypeSyntax? sendAsyncTypeArgSyntax = null;
                string? matchedInvokedName = null;
                ExpressionSyntax? messageExpr = null;
                ExpressionSyntax? cancellationTokenExpr = null;

                foreach (var inv in invocations)
                {
                    string? invokedName = null;
                    TypeSyntax? typeArg = null;
                    var expr = inv.Expression;

                    if (expr is IdentifierNameSyntax idn)
                    {
                        invokedName = idn.Identifier.Text;
                    }
                    else if (expr is GenericNameSyntax gns)
                    {
                        invokedName = gns.Identifier.Text;
                        if (gns.TypeArgumentList.Arguments.Count == 1)
                            typeArg = gns.TypeArgumentList.Arguments[0];
                    }
                    else if (expr is MemberAccessExpressionSyntax maes)
                    {
                        if (maes.Name is GenericNameSyntax gns2)
                        {
                            invokedName = gns2.Identifier.Text;
                            if (gns2.TypeArgumentList.Arguments.Count == 1)
                                typeArg = gns2.TypeArgumentList.Arguments[0];
                        }
                        else
                        {
                            invokedName = maes.Name.Identifier.Text;
                        }
                    }

                    if (invokedName != "SendAsync" && invokedName != "SendCommandAsync")
                        continue;

                    var args = inv.ArgumentList.Arguments;
                    if (args.Count >= 2)
                    {
                        var firstArg = args[0].Expression.ToString();
                        if (firstArg == firstParam.Name || firstArg == "c")
                        {
                            matchedInvocation = inv;
                            matchedInvokedName = invokedName;
                            sendAsyncTypeArgSyntax = typeArg;
                            messageExpr = args[1].Expression;
                            if (args.Count >= 3)
                            {
                                cancellationTokenExpr = args[2].Expression;
                            }
                            break;
                        }
                    }
                }

                if (matchedInvocation is null || messageExpr is null)
                    continue;

                bool isVoidCommand = matchedInvokedName == "SendCommandAsync";
                ITypeSymbol? innerTypeSymbol = null;
                ITypeSymbol? responseTypeSymbol = null;

                if (!isVoidCommand && sendAsyncTypeArgSyntax is not null)
                {
                    responseTypeSymbol = model.GetTypeInfo(sendAsyncTypeArgSyntax).Type;
                    var baseType = responseTypeSymbol;
                    while (baseType is not null)
                    {
                        if (baseType is INamedTypeSymbol nts && nts.IsGenericType && nts.Name == "ResponseBase")
                        {
                            innerTypeSymbol = nts.TypeArguments.FirstOrDefault();
                            break;
                        }
                        baseType = baseType.BaseType;
                    }
                }

                var className = methodSymbol.ContainingType.Name;
                var rpcClassName = className.Replace("WsExtensions", "RpcExtensions");
                if (rpcClassName == className)
                    rpcClassName = "MusicAssistantClientRpcExtensions";

                var paramListText = new StringBuilder();
                paramListText.Append('(');
                for (int i = 0; i < methodDecl.ParameterList.Parameters.Count; i++)
                {
                    var p = methodDecl.ParameterList.Parameters[i];
                    string pText;
                    if (i == 0)
                    {
                        var nameOnly = p.Identifier.Text;
                        var hasThis = p.Modifiers.Any(m => m.IsKind(SyntaxKind.ThisKeyword));
                        var prefix = hasThis ? "this " : string.Empty;
                        pText = prefix + "MusicAssistantClientRpc " + nameOnly;
                    }
                    else
                    {
                        pText = p.ToFullString().Trim();
                    }

                    if (i > 0)
                        paramListText.Append(", ");
                    paramListText.Append(pText);
                }
                paramListText.Append(')');

                string generatedReturn;
                string replacementInvoke;
                var ctArg = cancellationTokenExpr is not null ? $", {cancellationTokenExpr.ToFullString().Trim()}" : string.Empty;
                var msgText = messageExpr.ToFullString().Trim();

                if (isVoidCommand)
                {
                    generatedReturn = "System.Threading.Tasks.Task";
                    replacementInvoke = $"{firstParam.Name}.SendAsync({msgText}{ctArg})";
                }
                else if (innerTypeSymbol is not null)
                {
                    var innerName = innerTypeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
                    generatedReturn = $"System.Threading.Tasks.Task<{innerName}?>";
                    replacementInvoke = $"{firstParam.Name}.SendAsync<{innerName}>({msgText}{ctArg})";
                }
                else
                {
                    var respDisplay = responseTypeSymbol?.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat) ?? "System.Text.Json.JsonElement";
                    generatedReturn = $"System.Threading.Tasks.Task<{respDisplay}?>";
                    replacementInvoke = $"{firstParam.Name}.SendAsync<{respDisplay}>({msgText}{ctArg})";
                }

                var originalBody = methodDecl.Body?.ToFullString() ?? methodDecl.ExpressionBody?.ToFullString() ?? string.Empty;
                var rewrittenBody = originalBody.Replace(matchedInvocation.ToFullString(), replacementInvoke);

                var modifiers = methodDecl.Modifiers.ToFullString().Trim();
                if (!modifiers.Contains("async"))
                    modifiers += modifiers.Length > 0 ? " async" : "async";

                var methodName = methodDecl.Identifier.Text;
                var typeParams = methodDecl.TypeParameterList?.ToFullString() ?? string.Empty;

                var firstBrace = rewrittenBody.IndexOf('{');
                var lastBrace = rewrittenBody.LastIndexOf('}');
                string newBodyText = firstBrace >= 0 && lastBrace > firstBrace
                    ? rewrittenBody.Substring(firstBrace + 1, lastBrace - firstBrace - 1)
                    : rewrittenBody;

                var xmlDocText = ExtractXmlDocumentationFromSyntax(methodDecl);
                var methodSb = new StringBuilder();

                if (!string.IsNullOrWhiteSpace(xmlDocText))
                {
                    foreach (var line in xmlDocText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
                    {
                        if (!string.IsNullOrWhiteSpace(line))
                            methodSb.AppendLine("        " + line.TrimEnd());
                    }
                }

                methodSb.AppendLine($"        {modifiers} {generatedReturn} {methodName}{typeParams}{paramListText}");
                methodSb.AppendLine("        {");
                foreach (var line in newBodyText.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries))
                {
                    methodSb.AppendLine("            " + line.TrimEnd());
                }
                methodSb.AppendLine("        }");

                if (!methodsByClass.TryGetValue(rpcClassName, out var list))
                {
                    list = [];
                    methodsByClass[rpcClassName] = list;
                }
                list.Add(methodSb.ToString());
            }

            if (methodsByClass.Count > 0)
            {
                var outSb = new StringBuilder();
                outSb.AppendLine("// <auto-generated/>");
                outSb.AppendLine("#nullable enable");
                outSb.AppendLine("using System;");
                outSb.AppendLine("using System.Collections.Generic;");
                outSb.AppendLine("using System.Linq;");
                outSb.AppendLine("using System.Text.Json;");
                outSb.AppendLine("using System.Threading;");
                outSb.AppendLine("using System.Threading.Tasks;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Generators.Attributes;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Messages;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Models;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Models.Auth;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Models.Enums;");
                outSb.AppendLine("using SillyMIDI.MusicAssistant.Responses;");
                outSb.AppendLine();
                outSb.AppendLine("namespace SillyMIDI.MusicAssistant.RpcExtensions");
                outSb.AppendLine("{");

                foreach (var kv in methodsByClass)
                {
                    outSb.AppendLine($"    public static partial class {kv.Key}");
                    outSb.AppendLine("    {");
                    foreach (var methodText in kv.Value)
                    {
                        outSb.Append(methodText);
                        outSb.AppendLine();
                    }
                    outSb.AppendLine("    }");
                    outSb.AppendLine();
                }

                outSb.AppendLine("}");

                spc.AddSource("WsToRpc_generated.g.cs", SourceText.From(outSb.ToString(), Encoding.UTF8));
            }
        });
    }

    private static string ExtractXmlDocumentationFromSyntax(MethodDeclarationSyntax methodDecl)
    {
        var sb = new StringBuilder();

        if (methodDecl.AttributeLists.Count > 0)
        {
            var firstAttrList = methodDecl.AttributeLists[0];
            foreach (var trivia in firstAttrList.GetLeadingTrivia())
            {
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                {
                    AppendDocLines(sb, trivia.ToFullString());
                }
            }
        }

        if (sb.Length == 0)
        {
            foreach (var trivia in methodDecl.GetLeadingTrivia())
            {
                if (trivia.IsKind(SyntaxKind.SingleLineDocumentationCommentTrivia) ||
                    trivia.IsKind(SyntaxKind.MultiLineDocumentationCommentTrivia))
                {
                    AppendDocLines(sb, trivia.ToFullString());
                }
            }
        }

        return sb.ToString();
    }

    private static void AppendDocLines(StringBuilder sb, string docText)
    {
        var lines = docText.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
        foreach (var line in lines)
        {
            if (!string.IsNullOrWhiteSpace(line))
            {
                sb.Append("        ");
                sb.AppendLine(line.TrimStart());
            }
        }
    }
}
