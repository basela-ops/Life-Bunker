using System.Collections.Generic;

namespace AIToneSystem.Models
{
    public class ToneTraits
    {
        public float Warmth { get; set; }      // 0.0 (Stoic) to 1.0 (Heartfelt)
        public float Formality { get; set; }   // 0.0 (Slang) to 1.0 (Rigid)
        public float Verbosity { get; set; }   // 0.0 (Short) to 1.0 (Flowery)
        public float Wit { get; set; }         // 0.0 (Literal) to 1.0 (Sarcastic/Dry)
    }

    public class ToneProfile
    {
        public required string Name { get; set; }
        public required string BaseInstruction { get; set; }
        public ToneTraits Traits { get; set; } = new();
        public List<string> BannedWords { get; set; } = new();
        public Dictionary<string, List<string>> DialogLibrary { get; set; } = new();
    }
}