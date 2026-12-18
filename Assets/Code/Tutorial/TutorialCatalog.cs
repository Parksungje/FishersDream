using System.Collections.Generic;

namespace Code.Tutorial
{
    public static class TutorialCatalog
    {
        public static readonly IReadOnlyList<string> FishingPlace = new[]
        {
            "여기는 평화로운 낚시터입니다.",
            "마우스로 물가를 클릭하면 낚싯줄을 던질 수 있어요.",
            "획득한 물고기는 수족관에서 확인할 수 있습니다.",
            "물고기의 종류는 다양해요. 모두 모아 수족관을 채워보세요!"
        };

        private static readonly Dictionary<string, string> FishLines = new()
        {
            { "Shark", "거대한 상어를 잡았어요! 이런 녀석은 흔치 않아요." },
            { "Cherrydum", "체리처럼 귀여운 물고기, 체리덤을 낚았습니다!" },
            { "Cobaltwing", "푸른 날개를 가진 코발트윙! 신비한 색이 인상적이네요." },
            { "Redbelt", "붉은 띠가 인상적인 레드벨트, 당신의 낚시 실력이 놀랍군요!" },
            { "Silverdart", "은빛으로 번쩍이는 실버다트! 속도가 무기인 물고기입니다." },
            { "BluePuff", "푸르고 동그란 몸이 매력적인 블루퍼프! 귀여운 모습이 인상적입니다." },
            { "BubbleTang", "거품처럼 둥글고 생기 넘치는 버블탱! 활기찬 에너지가 느껴집니다." },
            { "DarkVelvet", "깊고 우아한 어둠의 빛깔, 다브밸벳! 부드러운 지느러미가 아름답습니다." },
            { "Dolphin", "지능적이고 빠른 돌고래! 바다의 명랑한 친구입니다." },
            { "FireTail", "불꽃처럼 붉은 꼬리가 인상적인 파이어테일! 열정이 느껴지는 물고기입니다." },
            { "GleamShark", "강렬하게 빛나는 빛나는 상어! 보기 드문 희귀한 상어입니다." },
            { "Purplejaw", "보라색 턱이 특징인 퍼플조우! 개성 넘치는 외형이 매력적입니다." },
            { "Scala", "길게 뻗은 지느러미가 돋보이는 스칼라! 우아하고 신비로운 물고기입니다." }
        };

        public static bool TryGetFishLine(string fishName, out string line) => FishLines.TryGetValue(fishName, out line);
    }
}
