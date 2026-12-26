using LocalPptSkillAgent.Services;
using Xunit;

namespace LocalPptSkillAgent.Tests
{
    public class SelectorParserTests
    {
        private readonly SelectorParser _parser = new SelectorParser();

        [Theory]
        [InlineData("見た目を整えて", "@current", "current")]
        [InlineData("@selected 揃える", "@selected", "selected")]
        [InlineData("前置き @slide:3 後置き", "@slide:3", "slide")]
        [InlineData("@3 図解にする", "@3", "slide")]
        [InlineData("@after:5 追加", "@after:5", "insert_after")]
        [InlineData("@before:2 追加", "@before:2", "insert_before")]
        [InlineData("@figures", "@figures", "figures")]
        [InlineData("user@all.example.org を翻訳して", "@current", "current")]
        [InlineData("@alliance @3を校閲して", "@3", "slide")]
        [InlineData("@1\t-\t4 要約", "@1-4", "slide_range")]
        [InlineData("@2 - 4AIの説明を翻訳して", "@2-4", "slide_range")]
        [InlineData("@slide:42API仕様を翻訳して", "@slide:42", "slide")]
        [InlineData("連絡先 user@123.net @selected", "@selected", "selected")]
        public void ParsesSelectors(string input, string raw, string type)
        {
            var result = _parser.Parse(input);
            Assert.Equal(raw, result.Raw);
            Assert.Equal(type, result.Type);
        }

        [Fact]
        public void UserSelectionWinsOverSuggestedScope()
        {
            Assert.Equal("@current", _parser.ResolveTarget("@current 要約", "@all"));
            Assert.Equal("@2-4", _parser.ResolveTarget("@2 - 4 要約", "@all"));
            Assert.Equal("@current", _parser.ResolveTarget("要約", "@all extra"));
            Assert.Equal("@current", _parser.ResolveTarget("要約", "@0"));
            Assert.Equal("@all", _parser.ResolveTarget("要約", " @all "));
        }

        [Theory]
        [InlineData("@3を校閲して", "@selected を校閲して")]
        [InlineData("@1 - 4\t翻訳", "@selected 翻訳")]
        [InlineData("@someone に連絡", "@selected @someone に連絡")]
        public void ChangingTargetPreservesInstruction(string input, string expected)
        {
            Assert.Equal(expected, SelectorParser.WithLeadingSelector(input, "@selected"));
        }

        [Fact]
        public void NormalizesReverseRange()
        {
            var result = _parser.Parse("@5-1");
            Assert.Equal(1, result.StartSlide);
            Assert.Equal(5, result.EndSlide);
        }
    }
}
