using System;
using System.Drawing;
using NowKit;

namespace NowPlay
{
    static class Program
    {
        [STAThread]
        static int Main(string[] a) => Host.Main2(a, new AppMeta { Name = "JustHarbor", OldNames = new[] { "HarborNow" }, Repo = "kgy9948/JustHarbor", Brand = Color.FromArgb(0xC7, 0x4B, 0x0A), BrandDark = Color.FromArgb(0xEA, 0x6F, 0x2E), DescKo = "등대 빛으로 배를 항구로 인도하는 밤바다", DescEn = "Guide ships home with a lighthouse beam", Cli = false, UpdateKo = "지키던 밤은 지금 점수로 기록하고 끝납니다. 별 · 순위 · 설정은 그대로 남습니다.", UpdateEn = "The night in progress ends with its current score. Your stars, scores and settings are kept." }, (off, w, h) => new Play(off, w, h));
    }
}
