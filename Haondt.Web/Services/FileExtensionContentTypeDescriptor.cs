namespace Haondt.Web.Services
{
    public interface IFileExtensionContentTypeDescriptor { string Extension { get; } string Type { get; } }
    public record struct FileExtensionContentTypeDescriptor(string Extension, string Type) : IFileExtensionContentTypeDescriptor;
}
