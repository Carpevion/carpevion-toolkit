using NUnit.Framework;
namespace Carpevion.Tests { public class SelectionWindowEntryPointTests { [Test] public void EntryPointExists()=>Assert.IsNotNull(typeof(Carpevion.EditorTools.SelectionWindow).GetMethod("Open")); } }
