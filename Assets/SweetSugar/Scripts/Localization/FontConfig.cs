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

using UnityEngine;
using TMPro;

namespace SweetSugar.Scripts.Localization
{
    /// <summary>
    /// 全局字体配置 - 支持多语言回退
    /// </summary>
    public class FontConfig : MonoBehaviour
    {
        [Header("主字体（英文/数字）")]
        public TMP_FontAsset mainFont;

        [Header("回退字体（中文/日文/韩文等）")]
        public TMP_FontAsset[] fallbackFonts;

        public static FontConfig Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
                ApplyFontSettings();
            }
            else
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 应用字体设置到所有 TextMeshPro 组件
        /// </summary>
        public void ApplyFontSettings()
        {
            // 设置 TMP 全局回退字体
            if (mainFont != null)
            {
               

                // 为所有 TextMeshPro 组件设置字体
                var allTextObjects = FindObjectsOfType<TextMeshProUGUI>(true);
                foreach (var textObj in allTextObjects)
                {
                    if (textObj.font != mainFont)
                    {
                        textObj.font = mainFont;
                        textObj.fontSharedMaterial = mainFont.material;
                    }
                }
            }
        }

        /// <summary>
        /// 检查文本是否包含中文/日文/韩文字符
        /// </summary>
        public static bool ContainsCJK(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;

            foreach (char c in text)
            {
                // 中日韩统一表意文字范围
                if (c >= 0x4E00 && c <= 0x9FFF) return true;
                // 日文假名
                if (c >= 0x3040 && c <= 0x30FF) return true;
                // 韩文
                if (c >= 0xAC00 && c <= 0xD7A3) return true;
            }
            return false;
        }
    }
}
