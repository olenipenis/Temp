using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using FlaUI.Core;
using FlaUI.UIA3;
using NUnit.Framework;


namespace lelele
{
    public class ClickerTest : IDisposable()
    {
        Application _app;
        UIA3Automation _automation;

        public ClickerTest()
        {
            _automation = new UIA3Automation();
            _app = Application.Launch(Path.Combine(Environment.CurrentDirectory,
                @"C:\Users\221\students\ispp55\lelelexunit\bin\Debug\net10.0-windows"));
        }

        [Fact]
        public void Counter_OnButtonClick_Increment()
        {
            var window = _app.GetMainWindow(_automation);
            Assert.NotNull(window);
            var button = window
                .FindFirstDescendant(x =>
                x.ByAutomationId("ClickerButton"))
                .AsButton();

            button.Click();

            var text = window
                 .FindFirstDescendant(x =>
                x.ByAutomationId("CounterLabel"))
                 .AsLabel();
            Assert.Equals("1", label.Text);
        }
        public void Dispose()
        {
            _automation.Dispose();
            _app.Close();
            _app.Dispose();

        }
    }
}
