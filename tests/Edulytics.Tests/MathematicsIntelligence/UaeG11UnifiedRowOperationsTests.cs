using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;
namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedRowOperationsTests
{
    const string Prefix="uae.g11.unified.u03.l04.";
    private static Dictionary<string,int> P(int mode)=>new(){{"a",2},{"b",-1},{"c",3},{"x",2},{"y",-1},{"z",4},{"k",2},{"mode",mode}};
    [Theory]
    [InlineData(0,"0")]
    [InlineData(1,"1")]
    [InlineData(2,"2")]
    public void IndependentRankClassifiesSystem(int mode,string answer)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_classification",P(mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_classification",P(mode),((mode+1)%3).ToString()));
    }
    [Fact]
    public void ExactSolutionAndFreeParameter()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"2,-1,4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"٢،−١،٤"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",P(1),"2,-1,3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"free_parameter_solution",P(2),"-26,7,11,-3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"free_parameter_solution",P(2),"-26,7,11,3"));
    }
    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void EchelonAndElementaryRowOperations(int mode)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_form",P(mode),mode.ToString()));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_form",P(mode),((mode+1)%3).ToString()));
        string answer=mode==0?"1,2,-1,-4":mode==1?"4,10,2,6":"4,9,-1,-5";
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation",P(mode),answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation",P(mode),"0,0,0,0"));
    }
    [Fact]
    public void AugmentedMatrixAndMalformedResponse()
    {
        var p=P(1);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"augmented_matrix",p,"1,2,-1,-4,2,5,1,3,-1,0,8,30"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"augmented_matrix",p,"1,2,-1,-4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"three_variable_solution",p,"2/0,-1,4"));
    }

    private static Dictionary<string,int> ExtendedP(int mode,int size=3,int scale=1)
    {
        var p=P(mode);p["w"]=2;p["size"]=size;p["scale"]=scale;return p;
    }
    [Fact]
    public void FullEchelonAndReducedFormsHaveIndependentRowSpan()
    {
        var p=ExtendedP(1);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_matrix",p,"1,2,-1,-4,0,1,3,11,0,0,1,4"));
        // An alternative row-equivalent echelon basis is valid, not required to match one algorithm.
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_matrix",p,"1,0,0,2,0,1,0,-1,0,0,1,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"echelon_matrix",p,"1,2,-1,-4,0,2,6,22,0,0,1,4"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",p,"1,0,0,2,0,1,0,-1,0,0,1,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",p,"1,2,-1,-4,0,1,3,11,0,0,1,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",p,"1,0,0,2,0,1,0,-1,0,0,1,5"));
    }
    [Fact]
    public void InconsistentAndDependentMatricesRetainAugmentedColumn()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",ExtendedP(0),"1,0,-7,0,0,1,3,0,0,0,0,1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",ExtendedP(2),"1,0,-7,-26,0,1,3,11,0,0,0,0"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",ExtendedP(0),"1,0,-7,-26,0,1,3,11,0,0,0,0"));
    }
    [Fact]
    public void FourVariableParameterAndScaledMatrix()
    {
        var p=ExtendedP(2,4,2);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"four_variable_free_parameter",p,"38,-18,-15,7,8,-2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"four_variable_free_parameter",p,"38,-18,-15,7,8,2"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"four_variable_augmented_matrix",p,"1/2,1,-1/2,1,0,1,5/2,1/2,3/2,9/2,-1/2,0,4,-1,13,0,1/2,1,-1,3/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"four_variable_augmented_matrix",p,"1,2,-1,2,0"));
    }
    [Theory]
    [InlineData("echelon_matrix")]
    [InlineData("reduced_matrix")]
    [InlineData("four_variable_free_parameter")]
    [InlineData("four_variable_augmented_matrix")]
    public void WrittenFixedSeedContract(string suffix)
    {
        var family=Prefix+suffix;
        Assert.True(ExactSkillContractQuestionEngine.SupportsFamily(family));
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var seed in new[]{20261130,20261201,20261202})
        {
            var questions=engine.Generate("PED:UAE-MOE-MATH:L11:UNIFIED:03:04","PED:UAE-MOE-MATH:L11:UNIFIED:03:04",[family],ExactSkillQuestionDifficulty.Standard,8,seed,[]).ToArray();
            Assert.NotEmpty(questions);
            foreach(var q in questions)
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999"));
                Assert.Contains(q.Prompt,ch=>ch>='\u0600'&&ch<='\u06ff');
                Assert.DoesNotContain("CorrectAnswer",q.Prompt);
            }
        }
    }


    [Fact]
    public void NativeLessonIdentityArabicAndSpatialFigures()
    {
        const string code="PED:UAE-MOE-MATH:L11:UNIFIED:03:04";
        var pack=Assert.Single(Edulytics.Data.Seeding.MathematicsCanonicalLessonContentSeeder.LoadEmbeddedDocuments(),x=>x.Lessons.Any(y=>y.LessonCode==code));
        Assert.Equal("ar",Assert.Single(Assert.Single(pack.Lessons,x=>x.LessonCode==code).Translations).CultureCode);
        var rich=Edulytics.Core.Curriculum.RichLessonContentV2Registry.Find(code,"ar");
        Assert.NotNull(rich);
        Assert.Equal(code,rich!.LessonCode);
        Assert.Equal("أنظمة المعادلات بثلاثة متغيرات والأنظمة الخطية متعددة المتغيرات وعمليات الصف الأولية",rich.Title);
        Assert.Null(Edulytics.Core.Curriculum.RichLessonContentV2Registry.Find(code,"en"));
        Assert.False(Edulytics.Services.LessonContent.LessonContentPolicy.IsUaeG11ArabicLesson("US-CCSS-MATH",code));
        Assert.False(Edulytics.Services.LessonContent.LessonContentPolicy.IsUaeG11ArabicLesson("UAE-MOE-MATH","PED:UAE-MOE-MATH:L11:ADVANCED:03:04"));
        Assert.Contains(rich.Visuals,v=>v.PrimaryLabel=="unit3-spatial-projection-v1"&&v.Title=="تقاطع المستويات في نقطة واحدة"&&v.Rows.Any(r=>r.Label=="(0,0,0)"&&r.Cells.SequenceEqual(new[]{"point","250","155"})));
        Assert.Contains(rich.Visuals,v=>v.Title=="مصفوفة مختزلة لثلاث معادلات بأربعة متغيرات");
    }


    [Fact]
    public void SourceTaskExactResponsesAndBoundaryCases()
    {
        var p=ExtendedP(1,2,2);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"two_variable_augmented_matrix",p,"1/2,1,0,1,5/2,-1/2"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"two_variable_augmented_matrix",p,"1,2,0,2,5,-1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"reduced_matrix",p,"1,0,2,0,1,-1"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"context_three_variable_solution",p,"4,3,6"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"context_three_variable_solution",p,"4,3,5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_coefficients_from_points",p,"2,-1,3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"quadratic_coefficients_from_points",p,"2,1,3"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"4,6"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"6,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"4,4"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"4,-3/2"));
    }
    [Theory]
    [InlineData(0,5,"0,3,1,1")]
    [InlineData(0,5,"0,1,3,1")]
    [InlineData(1,4,"1,4,4,2")]
    [InlineData(2,5,"2,3,1,2")]
    public void SourceOperationIdentificationAcceptsMathematicallyEquivalentResponse(int mode,int size,string answer)
    {
        var p=ExtendedP(mode,size);
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation_identification",p,answer));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"row_operation_identification",p,"2,1,1,0"));
    }
    [Theory]
    [InlineData("two_variable_augmented_matrix")]
    [InlineData("row_operation_identification")]
    [InlineData("context_three_variable_solution")]
    [InlineData("quadratic_coefficients_from_points")]
    [InlineData("parameter_consistency")]
    public void AdditionalSourceTasksWrittenFixedSeeds(string suffix)
    {
        string family=Prefix+suffix,code="PED:UAE-MOE-MATH:L11:UNIFIED:03:04";
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(family,out var renderer));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,renderer!.InteractionKind);
        var engine=new ExactSkillContractQuestionEngine();
        foreach(var seed in new[]{20261130,20261201,20261202})
            foreach(var q in engine.Generate(code,code,[family],ExactSkillQuestionDifficulty.Standard,8,seed,[]))
            {
                Assert.True(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,q.CorrectAnswer));
                Assert.False(ExactSkillContractQuestionEngine.Verify(family,q.Parameters,"999999"));
                Assert.Contains(q.Prompt,ch=>ch>='\u0600'&&ch<='\u06ff');
            }
    }


    [Fact]
    public void ParameterConsistencyAcceptsEquivalentExactRadicalPair()
    {
        var p=ExtendedP(2); // S=5; k=(3±√19)/5.
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"6,76,10"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"3,19,5"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"٣،١٩،٥"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"3,20,5"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"3,19,0"));
        p["x"]=0; // S=3; k=(2±√10)/3.
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"2,10,3"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"parameter_consistency",p,"1,10,3"));
    }
}
