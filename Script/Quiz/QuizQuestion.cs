using UnityEngine;

[CreateAssetMenu(menuName = "JavaQuiz/Question", fileName = "QuizQuestion")]
public class QuizQuestion : ScriptableObject
{
    [TextArea(2, 4)] public string questionText;
    [TextArea(2, 8)] public string codeText;

    [TextArea(1, 3)] public string choiceA;
    [TextArea(1, 3)] public string choiceB;
    [TextArea(1, 3)] public string choiceC;

    [Range(0, 2)] public int correctIndex;

    [TextArea(1, 4)] public string explanation;

    // š’Ç‰ÁF³‰ğ/•s³‰ğ‚ÌŒø‰Ê
    public JavaEffectType onCorrectEffect = JavaEffectType.UnitTestPassed;
    public JavaEffectType onWrongEffect = JavaEffectType.NullPointerException;
}

