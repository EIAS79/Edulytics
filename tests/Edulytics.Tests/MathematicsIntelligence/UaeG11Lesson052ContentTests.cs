using System.Text.Json;
using System.Text.Json.Serialization;
using Edulytics.Core.Curriculum;
using Edulytics.Data.Seeding;
using Edulytics.Services.LessonContent;

namespace Edulytics.Tests.MathematicsIntelligence;
public sealed class UaeG11Lesson052ContentTests
{
    private const string Lesson="PED:UAE-MOE-MATH:L11:UNIFIED:08:04";
    [Fact]
    public void ExactSourceIdentityArabicCanonicalRichParityAndWrongPathway()
    {
        Assert.True(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH",Lesson));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:08:04"));
        Assert.False(LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",Lesson));
        var pack=Assert.Single(MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==Lesson));
        CanonicalLessonContentPackContract.Validate(pack);
        var body=Assert.Single(pack.Lessons,x=>x.LessonCode==Lesson);
        var ar=Assert.Single(body.Translations);
        Assert.Equal("ar",ar.CultureCode);
        var rich=RichLessonContentV2Registry.Find(Lesson,"ar");
        Assert.NotNull(rich);
        Assert.Equal(Lesson,rich!.LessonCode);
        Assert.Equal(ar.Title,rich.Title);
        Assert.Equal(string.Join("\n\n",rich.ExplanationParagraphs),ar.Explanation);
        Assert.Equal(string.Join("\n\n",rich.WorkedExamples.Select(e=>string.Join("\n",e.Title,e.Question,e.Answer))),ar.WorkedExamples);
        Assert.Equal(string.Join("\n\n",rich.WorkedExamples.Select(e=>string.Join("\n",new[]{e.Title}.Concat(e.Steps)))),ar.StepByStepSolutions);
        Assert.Null(RichLessonContentV2Registry.Find(Lesson,"en"));
        Assert.Null(RichLessonContentV2Registry.Find("PED:UAE-MOE-MATH:L11:ADVANCED:08:04","ar"));
        Assert.Contains(rich.WorkedExamples,x=>x.Title.StartsWith("COOLDOWN-3",StringComparison.Ordinal));
        Assert.Contains(rich.Visuals,x=>x.Title.StartsWith("T1-Q59",StringComparison.Ordinal));
        Assert.Contains(rich.Visuals,x=>x.Title.StartsWith("CONCEPT-SPECIAL",StringComparison.Ordinal));
        Assert.Equal(Edulytics.Core.Enums.CanonicalLessonContentStatus.Published, pack.Status);
        Assert.True(LessonContentPolicy.CanExposeCanonicalBody(pack.Status));
    }
}
