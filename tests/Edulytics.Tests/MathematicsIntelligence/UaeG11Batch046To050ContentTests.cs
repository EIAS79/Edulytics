using System.Text.Json;
using System.Text.Json.Serialization;
using Edulytics.Core.Curriculum;
using Edulytics.Data.Seeding;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11Batch046To050ContentTests
{
    [Fact]
    public void EmbeddedCanonicalPackAndNativeRichContentLoadThroughRuntimeContracts()
    {
        var assembly=typeof(RichLessonContentV2Registry).Assembly;
        string resource=Assert.Single(assembly.GetManifestResourceNames(),n=>n.EndsWith("uae-g11-unified-ar-v2.lesson-content-pack.json",StringComparison.Ordinal));
        using var stream=assembly.GetManifestResourceStream(resource);
        Assert.NotNull(stream);
        var options=new JsonSerializerOptions{PropertyNameCaseInsensitive=true,Converters={new JsonStringEnumConverter()}};
        var document=JsonSerializer.Deserialize<CanonicalLessonContentPackDocument>(stream!,options)!;
        CanonicalLessonContentPackContract.Validate(document);
        CanonicalLessonContentMaterializer.Materialize(document);
        string[] suffixes=["07:05","07:06","07:07","08:01","08:02"];
        Assert.InRange(document.Lessons.Count,50,130);
        Assert.Equal(document.Lessons.Count,document.Lessons.Select(v=>v.LessonCode).Distinct().Count());
        var blueprint=Assert.Single(PedagogicalLessonBlueprintRegistry.LoadEmbeddedDocuments(),x=>x.PackCode=="UAE-MOE-MATH"&&x.LogicalLevel==11);
        Assert.Equal(blueprint.Lessons.OrderBy(x=>x.SortOrder).Take(document.Lessons.Count).Select(x=>x.LessonCode).OrderBy(x=>x),document.Lessons.Select(x=>x.LessonCode).OrderBy(x=>x));
        foreach(string suffix in suffixes)
        {
            string code="PED:UAE-MOE-MATH:L11:UNIFIED:"+suffix;
            var canonical=Assert.Single(document.Lessons,x=>x.LessonCode==code);
            var translated=Assert.Single(canonical.Translations,x=>x.CultureCode=="ar");
            var rich=RichLessonContentV2Registry.Find(code,"ar");
            Assert.NotNull(rich);
            Assert.Equal(translated.Title,rich!.Title);
            Assert.True(rich.WorkedExamples.Count>=3);
            Assert.NotEmpty(rich.Visuals);
            Assert.All(rich.WorkedExamples,e=>Assert.True(e.Steps.Count>=3,e.Title));
            Assert.Equal(string.Join("\n\n",rich.ExplanationParagraphs),translated.Explanation);
            Assert.Equal(string.Join("\n\n",rich.WorkedExamples.Select(e=>string.Join("\n",e.Title,e.Question,e.Answer))),translated.WorkedExamples);
            Assert.Equal(string.Join("\n\n",rich.WorkedExamples.Select(e=>string.Join("\n",new[]{e.Title}.Concat(e.Steps)))),translated.StepByStepSolutions);
            Assert.Null(RichLessonContentV2Registry.Find(code,"en"));
        }
    }
}
