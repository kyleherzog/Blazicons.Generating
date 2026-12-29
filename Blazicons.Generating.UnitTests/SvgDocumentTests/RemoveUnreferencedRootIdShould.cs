using Blazicons.Generating.Internals;

namespace Blazicons.Generating.UnitTests.SvgDocumentTests;

[TestClass]
public class RemoveUnreferencedRootIdShould
{
    [TestMethod]
    [DataRow("<svg id='icon' viewBox='0 0 24 24'><use href='#icon' /></svg>")]
    [DataRow("<svg id='icon' viewBox='0 0 24 24'><path fill='url(#icon)' /></svg>")]
    [DataRow("<svg id='icon' viewBox='0 0 24 24'><style>#icon path { opacity: .5; }</style><path d='M1 1' /></svg>")]
    public void KeepIdGivenReferencedByContent(string svg)
    {
        var doc = new SvgDocument(svg);

        doc.RemoveUnreferencedRootId();

        Assert.AreEqual("icon", doc.GetAttributes()["id"]);
    }

    [TestMethod]
    public void NotChangeAttributesGivenNoRootId()
    {
        var doc = new SvgDocument("<svg viewBox='0 0 24 24'><path d='M1 1' /></svg>");

        doc.RemoveUnreferencedRootId();

        Assert.HasCount(1, doc.GetAttributes());
    }

    [TestMethod]
    public void NotRemoveIdsFromDescendants()
    {
        var doc = new SvgDocument("<svg id='icon' viewBox='0 0 24 24'><path id='child' d='M1 1' /></svg>");

        doc.RemoveUnreferencedRootId();

        Assert.IsFalse(doc.GetAttributes().ContainsKey("id"));
        Assert.Contains("id='child'", doc.SvgNode.InnerHtml);
    }

    [TestMethod]
    [DataRow("<svg id='icon' viewBox='0 0 24 24'><path d='M1 1' /></svg>")]
    [DataRow("<svg id='icon' viewBox='0 0 24 24'><path id='icon-a' d='M1 1' /><use href='#icon-a' /></svg>")]
    public void RemoveIdGivenNotReferenced(string svg)
    {
        var doc = new SvgDocument(svg);

        doc.RemoveUnreferencedRootId();

        Assert.IsFalse(doc.GetAttributes().ContainsKey("id"));
    }
}