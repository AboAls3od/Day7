using Microsoft.AspNetCore.Razor.TagHelpers;

namespace WebApplication1.TagHelpers
{
    [HtmlTargetElement("book-availability")]
    public class BookAvailabilityTagHelper : TagHelper
    {
        [HtmlAttributeName("is-available")]
        public bool IsAvailable { get; set; }

        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";
            output.TagMode = TagMode.StartTagAndEndTag;

            var cssClass = IsAvailable ? "badge bg-success" : "badge bg-secondary";
            var text = IsAvailable ? "Available" : "Borrowed";

            output.Attributes.SetAttribute("class", cssClass);
            output.Content.SetContent(text);
        }
    }
}
