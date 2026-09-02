using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Diana.Scripts.KeyWords;

public class MyKeywords
{
    [CustomEnum("Escape")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Escape;
    
    // [CustomEnum("Faith")]
    // [KeywordProperties(AutoKeywordPosition.Before)]
    // public static CardKeyword Faith;
    
    [CustomEnum("Disturb")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Disturb;
    
    [CustomEnum("loved")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Loved;
    
    [CustomEnum("Heart")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Heart;
    
    [CustomEnum("Confidence")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Confidence;
    
    [CustomEnum("Kira")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Kira;
    
    [CustomEnum("Summon")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Summon;
    
    [CustomEnum("Memory")]
    [KeywordProperties(AutoKeywordPosition.After)]
    public static CardKeyword Memory;
    
    [CustomEnum("Show")]
    [KeywordProperties(AutoKeywordPosition.Before)]
    public static CardKeyword Show;
    
    [CustomEnum("Cheer")]
    [KeywordProperties(AutoKeywordPosition.None)]
    public static CardKeyword Cheer;
}