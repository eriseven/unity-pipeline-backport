using System.Linq;
using NUnit.Framework;
using Unity.Pipeline.Commands;
namespace Unity.Pipeline.Tests.Editor
{
    class ScreenshotCommandTests
    {
        [Test]
        public void RetiredScreenshot_IsAbsent_AndModernCaptureCommandsRemain()
        {
            var names = CommandRegistry.DiscoverCommands().Select(c => c.FullName).ToArray();
            CollectionAssert.DoesNotContain(names, "capture screenshot");
            CollectionAssert.Contains(names, "capture game_view");
            CollectionAssert.Contains(names, "capture scene_view");
        }
    }
}
