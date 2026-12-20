using Edulytics.Services.Mathematics;
using Edulytics.Core.Mathematics.Practice;

namespace Edulytics.Tests.MathematicsIntelligence;

public sealed class UaeG11UnifiedEquationSymbolicTests
{
    const string Prefix="uae.g11.unified.u01.l03.";
    const string Code="PED:UAE-MOE-MATH:L11:UNIFIED:01:03";
    static Dictionary<string,int> P(int m)=>new(){{"mode",m},{"a",2},{"b",3},{"c",4},{"d",5},{"e",6},{"g",8}};
    [Theory]
    [InlineData(0,"2(x-3)","2x-3")]
    [InlineData(1,"2x-x²","x²-2x")]
    [InlineData(2,"2x-3","3-2x")]
    [InlineData(3,"2x²","(2x)^2")]
    [InlineData(4,"x³-3","3-x³")]
    [InlineData(5,"x/2+3","(x+3)/2")]
    [InlineData(6,"2x³+3","2(x³+3)")]
    [InlineData(7,"(x-3)/2","x-3/2")]
    [InlineData(8,"x³+2x","x³+2")]
    public void WordTranslation(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"word_to_symbolic_expression",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"word_to_symbolic_expression",P(m),bad));
    }
    [Theory]
    [InlineData(0,"(2r-4)/3","(4-2r)/3")]
    [InlineData(1,"pv/(rt)","pv/r*t")]
    [InlineData(2,"e/c²","e/(2c)")]
    [InlineData(3,"(f+d)/k-b","(f+d-b)/k")]
    [InlineData(4,"w/(pi*r^3)","w/(pi*r^2)")]
    [InlineData(5,"2(u+v)-x","2u+v-x")]
    [InlineData(6,"(v-bt-c)/t²","(v-bt-c)/t")]
    [InlineData(7,"(mk-px)/y","mk-px/y")]
    [InlineData(8,"πr²h","πrh²")]
    [InlineData(9,"v/(πr²)","v/(πr)")]
    [InlineData(10,"s/(2πr)-r","(s-2πr)/(2πr)")]
    [InlineData(11,"2a/h-b1","(2a-b1)/h")]
    public void IsolateBySubstitution(int m,string good,string bad)
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"literal_formula_isolation",P(m),good));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"literal_formula_isolation",P(m),bad));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"literal_formula_isolation",P(m),"1/0"));
    }
    [Fact]
    public void BranchesAndDomainPreservation()
    {
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"distance_formula_branches",P(0),"y2±sqrt(d²-(x2-x1)^2)"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"distance_formula_branches",P(2),"x2±sqrt(d²-(y2-y1)^2)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"distance_formula_branches",P(2),"y2±sqrt(d²-(x2-x1)^2)"));
        var variant=P(1);variant["e"]=7;Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"literal_formula_isolation",variant,"pv/(2rt)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"distance_formula_branches",P(0),"y2+sqrt(d²-(x2-x1)^2)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"distance_formula_branches",P(0),"y2±sqrt(d²+(x2-x1)^2)"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"literal_formula_isolation",P(1),"pv/(rt)*v/v"));
        Assert.False(ExactSkillContractQuestionEngine.Verify(Prefix+"word_to_symbolic_expression",P(0),"2(x-3)*x/x"));
        Assert.True(ExactSkillContractQuestionEngine.Verify(Prefix+"word_to_symbolic_expression",P(0),"٢(س−٣)"));
    }
    [Theory]
    [InlineData("word_to_symbolic_expression")]
    [InlineData("literal_formula_isolation")]
    [InlineData("distance_formula_branches")]
    public void WrittenFixedSeeds(string name)
    {
        string f=Prefix+name;var engine=new ExactSkillContractQuestionEngine();
        Assert.True(LessonPracticeInteractionRegistry.TryResolve(f,out var c));
        Assert.Equal(LessonPracticeInteractionKind.StructuredEntry,c!.InteractionKind);
        foreach(int seed in Enumerable.Range(20261129,4))
        foreach(var item in engine.Generate(Code,Code,[f],ExactSkillQuestionDifficulty.Standard,name=="distance_formula_branches"?4:20,seed,[]))
        {
            Assert.True(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,item.CorrectAnswer));
            Assert.False(ExactSkillContractQuestionEngine.Verify(f,item.Parameters,"999999"));
            Assert.Contains(item.Prompt,ch=>ch is >= '\u0600' and <= '\u06ff');
            Assert.False(item.Parameters.ContainsKey("answer"));
        }
    }
}
