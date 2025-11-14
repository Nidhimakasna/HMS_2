using Microsoft.AspNetCore.Razor.TagHelpers;

namespace HMS.TagHelpers
{
    [HtmlTargetElement("Nidhi")]
    public class HelloWordTagHelper : TagHelper
    {
        public override void Process(TagHelperContext context, TagHelperOutput output)
        {
            output.TagName = "span";  // output tag ne span banaviye
            output.TagMode = TagMode.StartTagAndEndTag;
            output.Content.SetContent("Hello World");
        }
    }
}
