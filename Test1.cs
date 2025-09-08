

using Microsoft.VisualStudio.TestTools.UnitTesting;
using SubstringCheckApp;

namespace SubstringCheckApp.Tests
{
	[TestClass]
	public class SubstringCheckerTests
	{
		[TestMethod]
		public void FindSubstringDetails_SubstringFound_ReturnsCountAndPositions()
		{
			var checker = new SubstringChecker();
			string s1 = "abcdabcabd";
			string s2 = "ab";

			string result = checker.FindSubstringDetails(s1, s2);

			Assert.IsTrue(result.Contains("Number of times occurred = 3"));
			Assert.IsTrue(result.Contains("Index positions = 0, 4, 7"));
		}

		[TestMethod]
		public void FindSubstringDetails_SubstringNotFound_ReturnsNotFound()
		{
			var checker = new SubstringChecker();
			string s1 = "abcdabcabd";
			string s2 = "xy";

			string result = checker.FindSubstringDetails(s1, s2);

			Assert.AreEqual("Substring not found", result);
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void FindSubstringDetails_EmptyMainString_ThrowsException()
		{
			var checker = new SubstringChecker();
			checker.FindSubstringDetails("", "ab");
		}

		[TestMethod]
		[ExpectedException(typeof(ArgumentException))]
		public void FindSubstringDetails_EmptySubString_ThrowsException()
		{
			var checker = new SubstringChecker();
			checker.FindSubstringDetails("abcd", "");
		}
	}
}

//using Microsoft.VisualStudio.TestTools.UnitTesting;
//using System;
//using System.IO;

//namespace SubstringCheckApp.Tests
//{
//	[TestClass]
//	public class ExampleTests
//	{
//		[TestMethod]
//		public void Application_SubstringNotFound_PrintsNotFound()
//		{

//			string simulatedInput = "abcdef\nxyz\nn\n";

//			using (var sr = new StringReader(simulatedInput))
//			using (var sw = new StringWriter())
//			{
//				Console.SetIn(sr);
//				Console.SetOut(sw);

//				var e = new SubstringCheckApp.Example();
//				e.Application();

//				string output = sw.ToString();
//				Console.WriteLine("Captured Output:\n" + output); 

//				StringAssert.Contains(output, "Substring not found");
//				StringAssert.Contains(output, "Program Exited!");
//			}
//		}
//	}
//}
