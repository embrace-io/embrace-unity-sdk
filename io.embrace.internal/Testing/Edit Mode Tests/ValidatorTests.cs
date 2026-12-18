using EmbraceSDK.EditorView;
using NUnit.Framework;
using UnityEditor.Build;
using UnityEngine;

namespace EmbraceSDK.Tests
{
    public class ValidatorTests
    {
        private const string ValidAppId = "abcde";
        private const string ValidToken = "0123456789abcdef0123456789abcdef";

        [Test]
        public void ValidateIDAndToken_ReturnFalseForNullOrEmpty()
        {
            Assert.IsFalse(Validator.ValidateID(null));
            Assert.IsFalse(Validator.ValidateID(string.Empty));
            Assert.IsFalse(Validator.ValidateToken(null));
            Assert.IsFalse(Validator.ValidateToken(string.Empty));
        }

        [TestCase("")]
        [TestCase("abc")]
        public void ValidateConfiguration_iOS_ThrowsForInvalidAppId(string appId)
        {
            var config = ScriptableObject.CreateInstance<IOSConfiguration>();
            config.AppId = appId;
            config.SymbolUploadApiToken = ValidToken;
            var e = Assert.Throws<BuildFailedException>(() => Validator.ValidateConfiguration(config));
            StringAssert.Contains("APP_ID", e.Message);
            Object.DestroyImmediate(config);
        }

        [Test]
        public void ValidateConfiguration_iOS_DoesNotThrowForValidConfig()
        {
            var config = ScriptableObject.CreateInstance<IOSConfiguration>();
            config.AppId = ValidAppId;
            config.SymbolUploadApiToken = ValidToken;
            Assert.DoesNotThrow(() => Validator.ValidateConfiguration(config));
            Object.DestroyImmediate(config);
        }
    }
}
