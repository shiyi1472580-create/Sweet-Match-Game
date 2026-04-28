// // ©2015 - 2024 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace SweetSugar.Scripts.Localization
{
    /// <summary>
    /// 多语言字体管理器
    /// 根据当前语言自动切换对应的字体
    /// </summary>
    public class FontManager : MonoBehaviour
    {
        [Header("默认字体（英文/数字/符号）")]
        public TMP_FontAsset defaultFont;

        [Header("语言特定字体")]
        public LanguageFont[] languageFonts;

        public static FontManager Instance { get; private set; }

        private static Dictionary<string, TMP_FontAsset> _fontCache;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                InitFontCache();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 初始化字体缓存
        /// </summary>
        private void InitFontCache()
        {
            _fontCache = new Dictionary<string, TMP_FontAsset>(StringComparer.OrdinalIgnoreCase)
            {
                // 英文
                { "English", defaultFont },
                { "en", defaultFont },
                { "en-US", defaultFont },
                { "en-GB", defaultFont },

                // 俄文
                { "Russian", defaultFont },
                { "ru", defaultFont },
                { "ru-RU", defaultFont },
            };

            // 添加配置的语言字体
            if (languageFonts != null)
            {
                foreach (var langFont in languageFonts)
                {
                    if (!string.IsNullOrEmpty(langFont.languageCode) && langFont.font != null)
                    {
                        _fontCache[langFont.languageCode] = langFont.font;
                    }
                }
            }
        }

        /// <summary>
        /// 根据语言代码获取对应字体
        /// </summary>
        /// <param name="languageCode">语言代码 (如：Chinese, zh-CN, Russian 等)</param>
        /// <returns>对应的 TMP_FontAsset</returns>
        public static TMP_FontAsset GetFontForLanguage(string languageCode)
        {
            if (Instance == null)
            {
                return null;
            }

            if (string.IsNullOrEmpty(languageCode))
            {
                return Instance.defaultFont;
            }

            // 尝试精确匹配
            if (_fontCache.TryGetValue(languageCode, out var font))
            {
                return font;
            }

            // 尝试模糊匹配（如 "Chinese (Simplified)" 匹配 "Chinese"）
            foreach (var kvp in _fontCache)
            {
                if (kvp.Key.Contains(languageCode) || languageCode.Contains(kvp.Key))
                {
                    return kvp.Value;
                }
            }

            // 默认返回默认字体
            return Instance.defaultFont;
        }

        /// <summary>
        /// 刷新所有文本的字体
        /// </summary>
        public static void RefreshAllFonts()
        {
            var allTextObjects = FindObjectsOfType<LocalizeText>(true);
            foreach (var lt in allTextObjects)
            {
                lt.RefreshText();
            }
        }
    }

    /// <summary>
    /// 语言 - 字体映射配置
    /// </summary>
    [Serializable]
    public class LanguageFont
    {
        [Tooltip("语言代码，如：Chinese, zh-CN, Russian, Japanese 等")]
        public string languageCode;

        [Tooltip("对应的 TMP 字体资源")]
        public TMP_FontAsset font;
    }
}
