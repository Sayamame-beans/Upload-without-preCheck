using UnityEditor;

namespace Sayabeans.UploadWithoutPreCheck.Editor
{
    internal static class UploadWithoutPreCheck
    {
        private const string menuName = "GameObject/[VRChat] Upload without pre-check";
        private const int menuPriority = 21;

        [MenuItem(menuName, false, menuPriority)]
        internal static void ShowDialog()
        {
            EditorUtility.DisplayDialog("[Upload without pre-check] This tool is obsolete!",
            "Since VRChat SDK 3.8.1, attempts to upload are now possible even if the avatar is over the Hard Limit at pre-build check.\n"
            + "Therefore, avatar uploads using this tool are now obsolete.\n\n"
            + "VRChat SDK 3.8.1以降、アバターがビルド前チェックの時点でHard Limitに引っ掛かっていても、そのままアップロードを試みることが出来るようになりました。\n"
            + "そのため、本ツールを用いたアバターのアップロードは廃止されました。", "OK");
            return;
        }
    }
}
