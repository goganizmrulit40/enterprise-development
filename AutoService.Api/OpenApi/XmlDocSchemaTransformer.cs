using System.Reflection;
using System.Xml.Linq;
using AutoService.Contracts.Dtos;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;

namespace AutoService.Api.OpenApi;

/// <summary>
/// Трансформер схем OpenAPI, подставляющий описания из XML-комментариев сборки контрактов.
/// </summary>
public static class XmlDocSchemaTransformer
{
    private static readonly Lazy<XDocument?> _xmlDoc = new(LoadContractsXmlDoc);

    /// <summary>
    /// Заполнить описание схемы и её свойств summary из XML-документации.
    /// </summary>
    public static Task Transform(OpenApiSchema schema, OpenApiSchemaTransformerContext context, CancellationToken cancellationToken)
    {
        var doc = _xmlDoc.Value;
        var type = context.JsonTypeInfo?.Type;
        if (doc?.Root is null || type is null)
            return Task.CompletedTask;

        schema.Description ??= GetSummary(doc, $"T:{type.FullName}");

        if (schema.Properties is null)
            return Task.CompletedTask;

        foreach (var (jsonName, propertySchema) in schema.Properties)
        {
            var property = type.GetProperty(jsonName,
                BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (property is null)
                continue;

            var summary = GetSummary(doc, $"P:{type.FullName}.{property.Name}");
            if (summary is not null)
                propertySchema.Description ??= summary;
        }

        return Task.CompletedTask;
    }

    private static XDocument? LoadContractsXmlDoc()
    {
        var assemblyName = typeof(CarDto).Assembly.GetName().Name;
        var path = Path.Combine(AppContext.BaseDirectory, $"{assemblyName}.xml");
        return File.Exists(path) ? XDocument.Load(path) : null;
    }

    private static string? GetSummary(XDocument doc, string memberName)
    {
        return doc.Root?
            .Elements("members")
            .Elements("member")
            .FirstOrDefault(m => (string?)m.Attribute("name") == memberName)?
            .Element("summary")?
            .Value.Trim();
    }
}
