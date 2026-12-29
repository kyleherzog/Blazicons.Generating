using Blazicons.Generating.Internals;

namespace Blazicons.Generating.UnitTests.SvgDocumentTests;

[TestClass]
public class RemoveWhitespaceBetweenTagsShould
{
    [TestMethod]
    [DataRow("<svg><text><tspan>A</tspan> <tspan>B</tspan></text></svg>")]
    [DataRow("<svg><foreignObject><b>A</b> <b>B</b></foreignObject></svg>")]
    public void PreserveWhitespaceGivenTextContent(string svg)
    {
        var doc = new SvgDocument(svg);
        var expected = doc.SvgNode.InnerHtml;

        doc.RemoveWhitespaceBetweenTags();

        Assert.AreEqual(expected, doc.SvgNode.InnerHtml);
        Assert.Contains("> <", doc.SvgNode.InnerHtml);
    }

    [TestMethod]
    public void RemoveWhitespaceGivenNestedElements()
    {
        var doc = new SvgDocument("<svg>\r\n  <defs>\r\n    <path id='a' d='M1 1'></path>\r\n  </defs>\n\t<g> <use href='#a'></use> </g>\n</svg>");

        doc.RemoveWhitespaceBetweenTags();

        Assert.AreEqual("<defs><path id='a' d='M1 1'></path></defs><g><use href='#a'></use></g>", doc.SvgNode.InnerHtml);
    }

    [TestMethod]
    public void RemoveWhitespaceGivenScrubWithComments()
    {
        var doc = new SvgDocument("<svg>\n  <!-- one -->\n  <path d='M1 1'></path>\n  <!-- two -->\n</svg>");

        doc.Scrub();

        Assert.AreEqual("<path d='M1 1'></path>", doc.SvgNode.InnerHtml);
    }
}
