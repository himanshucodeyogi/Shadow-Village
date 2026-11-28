using UnityEngine;

namespace Game.UI
{
    /// <summary>Store page and privacy policy links (PRD 6.7, Sec. 15).</summary>
    public static class ExternalLinks
    {
        /// <summary>
        /// Must point at the hosted privacy policy before the first Play Store upload (Sec. 15).
        /// </summary>
        public const string PrivacyPolicyUrl = "https://example.com/shadow-blade/privacy";

        public static void OpenStorePage()
        {
            string id = Application.identifier;
            Application.OpenURL(Application.platform == RuntimePlatform.Android
                ? $"market://details?id={id}"
                : $"https://play.google.com/store/apps/details?id={id}");
        }

        public static void OpenPrivacyPolicy() => Application.OpenURL(PrivacyPolicyUrl);
    }
}
