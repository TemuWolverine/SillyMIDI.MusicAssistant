using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;

namespace SillyMIDI.MusicAssistant.Generators;

[Generator]
public class NotifyPropertyChangedSourceGenerator : IIncrementalGenerator
{
    private const string InpcAttrName = "SillyMIDI.MusicAssistant.Generators.Attributes.NotifyPropertyChangedAttribute";
    private const string InpcPropAttrName = "SillyMIDI.MusicAssistant.Generators.Attributes.NotifyingPropertyAttribute";
    private const string InpcAlsoForAttrName = "SillyMIDI.MusicAssistant.Generators.Attributes.AlsoNotifyForAttribute";
    private const string PropertyChangedEventArgsFqn = "System.ComponentModel.PropertyChangedEventArgs";

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var models = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                InpcAttrName,
                predicate: static (node, _) => node is ClassDeclarationSyntax,
                transform: static (ctx, _) => ExtractClassModel(ctx))
            .Where(static model => model is not null);

        context.RegisterSourceOutput(models, static (spc, model) =>
        {
            if (model is null)
                return;

            EmitClass(spc, model);
        });
    }

    private static ClassModel? ExtractClassModel(GeneratorAttributeSyntaxContext ctx)
    {
        if (ctx.TargetSymbol is not INamedTypeSymbol classSymbol)
            return null;

        var propBuilder = ImmutableArray.CreateBuilder<PropertyModel>();
        foreach (var prop in classSymbol.GetMembers().OfType<IPropertySymbol>())
        {
            if (prop.IsReadOnly || prop.IsStatic)
                continue;

            var isNotifying = false;
            var alsoBuilder = ImmutableArray.CreateBuilder<string>();

            foreach (var ad in prop.GetAttributes())
            {
                var attrName = ad.AttributeClass?.ToDisplayString();
                if (attrName == InpcPropAttrName)
                {
                    isNotifying = true;
                }
                else if (attrName == InpcAlsoForAttrName &&
                         ad.ConstructorArguments.Length > 0 &&
                         ad.ConstructorArguments[0].Value is string target &&
                         !string.IsNullOrEmpty(target))
                {
                    alsoBuilder.Add(target);
                }
            }

            if (!isNotifying)
                continue;

            var needsDefaultInit = prop.Type.IsReferenceType && prop.NullableAnnotation != NullableAnnotation.Annotated;
            propBuilder.Add(new PropertyModel(
                prop.Name,
                prop.Type.ToDisplayString(),
                needsDefaultInit,
                new EquatableArray<string>(alsoBuilder.ToImmutable())));
        }

        if (propBuilder.Count == 0)
            return null;

        var baseImplementsInpc = false;
        var baseHasOnPropertyChangedString = false;
        var baseHasOnPropertyChangedArgs = false;

        var baseType = classSymbol.BaseType;
        while (baseType is not null && baseType.SpecialType != SpecialType.System_Object)
        {
            var hasInpcAttr = baseType.GetAttributes().Any(ad => ad.AttributeClass?.ToDisplayString() == InpcAttrName);
            if (hasInpcAttr)
            {
                baseImplementsInpc = true;
                baseHasOnPropertyChangedString = true;
                baseHasOnPropertyChangedArgs = true;
            }
            else if (baseType.GetMembers("PropertyChanged").OfType<IEventSymbol>().Any())
            {
                baseImplementsInpc = true;
            }

            foreach (var method in baseType.GetMembers("OnPropertyChanged").OfType<IMethodSymbol>())
            {
                if (method.Parameters.Length == 1)
                {
                    var paramType = method.Parameters[0].Type.ToDisplayString();
                    if (paramType == "string")
                        baseHasOnPropertyChangedString = true;
                    else if (paramType == PropertyChangedEventArgsFqn)
                        baseHasOnPropertyChangedArgs = true;
                }
            }

            baseType = baseType.BaseType;
        }

        var ns = classSymbol.ContainingNamespace.IsGlobalNamespace
            ? string.Empty
            : classSymbol.ContainingNamespace.ToDisplayString();

        return new ClassModel(
            ns,
            classSymbol.Name,
            baseImplementsInpc,
            baseHasOnPropertyChangedString,
            baseHasOnPropertyChangedArgs,
            new EquatableArray<PropertyModel>(propBuilder.ToImmutable()));
    }

    private static void EmitClass(SourceProductionContext spc, ClassModel model)
    {
        var sb = new StringBuilder();
        sb.AppendLine("// <auto-generated/>");
        sb.AppendLine("#nullable enable");
        if (!string.IsNullOrEmpty(model.Namespace))
        {
            sb.AppendLine($"namespace {model.Namespace}");
            sb.AppendLine("{");
        }

        var baseList = model.BaseImplementsInpc ? string.Empty : " : System.ComponentModel.INotifyPropertyChanged";
        sb.AppendLine($"public partial class {model.ClassName}{baseList}");
        sb.AppendLine("{");

        if (!model.BaseImplementsInpc)
        {
            sb.AppendLine("    public event System.ComponentModel.PropertyChangedEventHandler? PropertyChanged;");
        }
        if (!model.BaseHasOnPropertyChangedString)
        {
            sb.AppendLine("    protected void OnPropertyChanged(string propertyName) => PropertyChanged?.Invoke(this, new System.ComponentModel.PropertyChangedEventArgs(propertyName));");
        }
        if (!model.BaseHasOnPropertyChangedArgs)
        {
            sb.AppendLine("    protected void OnPropertyChanged(System.ComponentModel.PropertyChangedEventArgs args) => PropertyChanged?.Invoke(this, args);");
        }

        // Emit deduplicated static cached PropertyChangedEventArgs instances for zero-allocation notifications.
        var cachedArgsFields = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var prop in model.Properties)
        {
            if (!cachedArgsFields.ContainsKey(prop.Name))
            {
                var argsField = $"_s{prop.Name}ChangedEventArgs";
                cachedArgsFields[prop.Name] = argsField;
                sb.AppendLine($"    private static readonly System.ComponentModel.PropertyChangedEventArgs {argsField} = new(nameof({prop.Name}));");
            }

            foreach (var also in prop.AlsoNotifyFor)
            {
                if (!cachedArgsFields.ContainsKey(also))
                {
                    var argsField = $"_s{also}ChangedEventArgs";
                    cachedArgsFields[also] = argsField;
                    sb.AppendLine($"    private static readonly System.ComponentModel.PropertyChangedEventArgs {argsField} = new(\"{also}\");");
                }
            }
        }

        foreach (var prop in model.Properties)
        {
            var field = $"_{char.ToLowerInvariant(prop.Name[0])}{prop.Name.Substring(1)}";
            var defaultInit = prop.NeedsDefaultInit ? " = default!;" : ";";

            sb.AppendLine($"    private {prop.TypeName} {field}{defaultInit}");
            sb.AppendLine($"    public partial {prop.TypeName} {prop.Name}");
            sb.AppendLine("    {");
            sb.AppendLine($"        get => {field};");
            sb.AppendLine("        set");
            sb.AppendLine("        {");
            sb.AppendLine($"            if (!System.Collections.Generic.EqualityComparer<{prop.TypeName}>.Default.Equals({field}, value))");
            sb.AppendLine("            {");
            sb.AppendLine($"                {field} = value;");
            sb.AppendLine($"                OnPropertyChanged({cachedArgsFields[prop.Name]});");
            foreach (var also in prop.AlsoNotifyFor)
            {
                sb.AppendLine($"                OnPropertyChanged({cachedArgsFields[also]});");
            }
            sb.AppendLine("            }");
            sb.AppendLine("        }");
            sb.AppendLine("    }");
        }

        sb.AppendLine("}");
        if (!string.IsNullOrEmpty(model.Namespace))
        {
            sb.AppendLine("}");
        }

        var hintPrefix = string.IsNullOrEmpty(model.Namespace)
            ? string.Empty
            : model.Namespace.Replace('.', '_') + "_";
        spc.AddSource($"{hintPrefix}{model.ClassName}_INPC.g.cs", SourceText.From(sb.ToString(), Encoding.UTF8));
    }

    private sealed class ClassModel : IEquatable<ClassModel>
    {
        public string Namespace { get; }
        public string ClassName { get; }
        public bool BaseImplementsInpc { get; }
        public bool BaseHasOnPropertyChangedString { get; }
        public bool BaseHasOnPropertyChangedArgs { get; }
        public EquatableArray<PropertyModel> Properties { get; }

        public ClassModel(
            string ns,
            string className,
            bool baseImplementsInpc,
            bool baseHasOnPropertyChangedString,
            bool baseHasOnPropertyChangedArgs,
            EquatableArray<PropertyModel> properties)
        {
            Namespace = ns;
            ClassName = className;
            BaseImplementsInpc = baseImplementsInpc;
            BaseHasOnPropertyChangedString = baseHasOnPropertyChangedString;
            BaseHasOnPropertyChangedArgs = baseHasOnPropertyChangedArgs;
            Properties = properties;
        }

        public bool Equals(ClassModel? other)
        {
            if (ReferenceEquals(this, other)) return true;
            if (other is null) return false;
            return Namespace == other.Namespace &&
                   ClassName == other.ClassName &&
                   BaseImplementsInpc == other.BaseImplementsInpc &&
                   BaseHasOnPropertyChangedString == other.BaseHasOnPropertyChangedString &&
                   BaseHasOnPropertyChangedArgs == other.BaseHasOnPropertyChangedArgs &&
                   Properties.Equals(other.Properties);
        }

        public override bool Equals(object? obj) => Equals(obj as ClassModel);

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = Namespace.GetHashCode();
                hash = (hash * 31) + ClassName.GetHashCode();
                hash = (hash * 31) + BaseImplementsInpc.GetHashCode();
                hash = (hash * 31) + BaseHasOnPropertyChangedString.GetHashCode();
                hash = (hash * 31) + BaseHasOnPropertyChangedArgs.GetHashCode();
                hash = (hash * 31) + Properties.GetHashCode();
                return hash;
            }
        }
    }

    private readonly struct PropertyModel : IEquatable<PropertyModel>
    {
        public string Name { get; }
        public string TypeName { get; }
        public bool NeedsDefaultInit { get; }
        public EquatableArray<string> AlsoNotifyFor { get; }

        public PropertyModel(string name, string typeName, bool needsDefaultInit, EquatableArray<string> alsoNotifyFor)
        {
            Name = name;
            TypeName = typeName;
            NeedsDefaultInit = needsDefaultInit;
            AlsoNotifyFor = alsoNotifyFor;
        }

        public bool Equals(PropertyModel other)
            => Name == other.Name &&
               TypeName == other.TypeName &&
               NeedsDefaultInit == other.NeedsDefaultInit &&
               AlsoNotifyFor.Equals(other.AlsoNotifyFor);

        public override bool Equals(object? obj) => obj is PropertyModel other && Equals(other);

        public override int GetHashCode()
        {
            unchecked
            {
                var hash = Name.GetHashCode();
                hash = (hash * 31) + TypeName.GetHashCode();
                hash = (hash * 31) + NeedsDefaultInit.GetHashCode();
                hash = (hash * 31) + AlsoNotifyFor.GetHashCode();
                return hash;
            }
        }
    }
}
