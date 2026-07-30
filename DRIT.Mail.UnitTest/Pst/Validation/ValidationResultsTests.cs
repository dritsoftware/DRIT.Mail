namespace DRIT.Mail.Pst.UnitTest.Validation
{
    using System;
    using System.IO;

    using DRIT.Mail.Pst.Validation;

    using Microsoft.VisualStudio.TestTools.UnitTesting;

    [TestClass]
    public class ValidationResultsTests
    {
        // ------------------------------------------------------------------ //
        //  Backward compatibility — Items (legacy string list)
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Items_NewInstance_IsEmpty()
        {
            var results = new ValidationResults();

            Assert.AreEqual(0, results.Items.Count);
        }

        [TestMethod]
        public void Items_AddString_LegacyApiStillWorks()
        {
            var results = new ValidationResults();

            results.Items.Add("something is wrong");

            Assert.AreEqual(1, results.Items.Count);
            Assert.AreEqual("something is wrong", results.Items[0]);
        }

        [TestMethod]
        public void Issues_NewInstance_IsEmpty()
        {
            var results = new ValidationResults();

            Assert.AreEqual(0, results.Issues.Count);
        }

        // ------------------------------------------------------------------ //
        //  AddError
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void AddError_AddsToBothIssuesAndItems()
        {
            var results = new ValidationResults();

            results.AddError("NDB", "HeapOnNodeBlock", "bad header");

            Assert.AreEqual(1, results.Issues.Count);
            Assert.AreEqual(1, results.Items.Count);
            Assert.AreEqual("bad header", results.Items[0]);
        }

        [TestMethod]
        public void AddError_SetsErrorSeverity()
        {
            var results = new ValidationResults();

            results.AddError("LTP", "BTreeOnHeap", "corrupt data");

            Assert.AreEqual(ValidationSeverity.Error, results.Issues[0].Severity);
        }

        [TestMethod]
        public void AddError_WithOffset_SetsOffset()
        {
            var results = new ValidationResults();

            results.AddError("NDB", "BtPagesManager", "bad page", 0x1000);

            Assert.AreEqual(0x1000, results.Issues[0].Offset);
        }

        [TestMethod]
        public void AddError_WithOffsetAndNodeId_SetsBoth()
        {
            var results = new ValidationResults();

            results.AddError("NDB", "NodeDatabase", "missing node", 0x2000, 0x8022);

            Assert.AreEqual(0x2000, results.Issues[0].Offset);
            Assert.AreEqual(0x8022, results.Issues[0].NodeId);
        }

        [TestMethod]
        public void AddError_WithException_SetsException()
        {
            var results = new ValidationResults();
            var ex = new InvalidOperationException("boom");

            results.AddError("LTP", "PropertyContext", "read failed", ex);

            Assert.AreSame(ex, results.Issues[0].Exception);
        }

        // ------------------------------------------------------------------ //
        //  AddWarning / AddInfo
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void AddWarning_SetsWarningSeverity()
        {
            var results = new ValidationResults();

            results.AddWarning("PhysicalLayout", "CrcValidator", "CRC mismatch");

            Assert.AreEqual(ValidationSeverity.Warning, results.Issues[0].Severity);
            Assert.AreEqual(1, results.Items.Count);
        }

        [TestMethod]
        public void AddInfo_SetsInfoSeverity()
        {
            var results = new ValidationResults();

            results.AddInfo("Folders", "FolderHierarchy", "deep hierarchy");

            Assert.AreEqual(ValidationSeverity.Info, results.Issues[0].Severity);
            Assert.AreEqual(1, results.Items.Count);
        }

        // ------------------------------------------------------------------ //
        //  HasErrors / HasWarnings
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void HasErrors_NoIssues_ReturnsFalse()
        {
            var results = new ValidationResults();

            Assert.IsFalse(results.HasErrors);
        }

        [TestMethod]
        public void HasErrors_WithError_ReturnsTrue()
        {
            var results = new ValidationResults();
            results.AddError("NDB", "Test", "err");

            Assert.IsTrue(results.HasErrors);
        }

        [TestMethod]
        public void HasErrors_WithOnlyWarning_ReturnsFalse()
        {
            var results = new ValidationResults();
            results.AddWarning("NDB", "Test", "warn");

            Assert.IsFalse(results.HasErrors);
            Assert.IsTrue(results.HasWarnings);
        }

        [TestMethod]
        public void HasWarnings_NoIssues_ReturnsFalse()
        {
            var results = new ValidationResults();

            Assert.IsFalse(results.HasWarnings);
        }

        // ------------------------------------------------------------------ //
        //  CountBySeverity
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void CountBySeverity_MixedSeverities_CountsCorrectly()
        {
            var results = new ValidationResults();
            results.AddError("NDB", "A", "e1");
            results.AddWarning("LTP", "B", "w1");
            results.AddError("NDB", "C", "e2");
            results.AddInfo("Folders", "D", "i1");

            Assert.AreEqual(2, results.CountBySeverity(ValidationSeverity.Error));
            Assert.AreEqual(1, results.CountBySeverity(ValidationSeverity.Warning));
            Assert.AreEqual(1, results.CountBySeverity(ValidationSeverity.Info));
        }

        // ------------------------------------------------------------------ //
        //  Clear
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void Clear_RemovesAllIssuesAndItems()
        {
            var results = new ValidationResults();
            results.AddError("NDB", "A", "e1");
            results.Items.Add("legacy");

            results.Clear();

            Assert.AreEqual(0, results.Issues.Count);
            Assert.AreEqual(0, results.Items.Count);
            Assert.IsFalse(results.HasErrors);
        }

        // ------------------------------------------------------------------ //
        //  Mixed legacy + structured API
        // ------------------------------------------------------------------ //

        [TestMethod]
        public void MixedLegacyAndStructuredApi_BothWorkTogether()
        {
            var results = new ValidationResults();

            results.Items.Add("legacy message");
            results.AddError("NDB", "HeapOnNodeBlock", "structured error");

            Assert.AreEqual(2, results.Items.Count);
            Assert.AreEqual(1, results.Issues.Count);
            Assert.AreEqual("structured error", results.Issues[0].Message);
            Assert.IsTrue(results.HasErrors);
        }
    }

    [TestClass]
    public class ValidationIssueTests
    {
        [TestMethod]
        public void Constructor_SetsAllProperties()
        {
            var issue = new ValidationIssue(
                ValidationSeverity.Error, "NDB", "HeapOnNodeBlock", "bad sig");

            Assert.AreEqual(ValidationSeverity.Error, issue.Severity);
            Assert.AreEqual("NDB", issue.Layer);
            Assert.AreEqual("HeapOnNodeBlock", issue.Component);
            Assert.AreEqual("bad sig", issue.Message);
        }

        [TestMethod]
        public void ToString_IncludesSeverityLayerComponentMessage()
        {
            var issue = new ValidationIssue
            {
                Severity = ValidationSeverity.Error,
                Layer = "LTP",
                Component = "BTreeOnHeap",
                Message = "corrupt root"
            };

            string s = issue.ToString();

            StringAssert.Contains(s, "Error");
            StringAssert.Contains(s, "LTP");
            StringAssert.Contains(s, "BTreeOnHeap");
            StringAssert.Contains(s, "corrupt root");
        }

        [TestMethod]
        public void ToString_WithOffset_IncludesOffset()
        {
            var issue = new ValidationIssue
            {
                Severity = ValidationSeverity.Warning,
                Layer = "NDB",
                Component = "CrcValidator",
                Message = "CRC mismatch",
                Offset = 0x1000
            };

            StringAssert.Contains(issue.ToString(), "0x1000");
        }

        [TestMethod]
        public void ToString_WithNodeId_IncludesNodeId()
        {
            var issue = new ValidationIssue
            {
                Severity = ValidationSeverity.Error,
                Layer = "NDB",
                Component = "NodeDatabase",
                Message = "missing node",
                NodeId = 0x8022
            };

            StringAssert.Contains(issue.ToString(), "0x8022");
        }
    }

    [TestClass]
    public class PstFormatExceptionTests
    {
        [TestMethod]
        public void Constructor_Message_SetsMessage()
        {
            var ex = new PstFormatException("cannot read header");

            Assert.AreEqual("cannot read header", ex.Message);
        }

        [TestMethod]
        public void Constructor_MessageAndInner_SetsInnerException()
        {
            var inner = new IOException("disk error");
            var ex = new PstFormatException("cannot read header", inner);

            Assert.AreSame(inner, ex.InnerException);
        }

        [TestMethod]
        public void Constructor_Issue_SetsIssueAndMessage()
        {
            var issue = new ValidationIssue(
                ValidationSeverity.Error, "PhysicalLayout", "PstFile", "bad format");

            var ex = new PstFormatException(issue);

            Assert.AreSame(issue, ex.Issue);
            StringAssert.Contains(ex.Message, "bad format");
        }

        [TestMethod]
        public void IsException_CanBeCaughtAsBase()
        {
            try
            {
                throw new PstFormatException("test");
            }
            catch (Exception)
            {
                return;
            }
            Assert.Fail("PstFormatException should be catchable as Exception");
        }
    }

    [TestClass]
    public class ValidationIssueRepairTests
    {
        [TestMethod]
        public void RepairAction_NullByDefault()
        {
            var issue = new ValidationIssue();

            Assert.IsNull(issue.RepairAction);
            Assert.IsFalse(issue.IsRepairable);
        }

        [TestMethod]
        public void RepairAction_Set_MakesIssueRepairable()
        {
            var issue = new ValidationIssue();
            issue.RepairAction = i => { };

            Assert.IsTrue(issue.IsRepairable);
        }
    }

    [TestClass]
    public class PstRepairTests
    {
        [TestMethod]
        public void Constructor_NullResults_Throws()
        {
            Assert.ThrowsException<ArgumentNullException>(() => new PstRepair(null));
        }

        [TestMethod]
        public void RepairableIssueCount_NoRepairableIssues_ReturnsZero()
        {
            var results = new ValidationResults();
            results.AddError("NDB", "Test", "no repair");
            var repair = new PstRepair(results);

            Assert.AreEqual(0, repair.RepairableIssueCount);
        }

        [TestMethod]
        public void RepairableIssueCount_WithRepairableIssues_ReturnsCount()
        {
            var results = new ValidationResults();
            var issue = new ValidationIssue
            {
                Severity = ValidationSeverity.Error,
                Layer = "LTP",
                Component = "HeapOnNodeValidator",
                Message = "bad ibHnpm",
                RepairAction = i => { }
            };
            results.Issues.Add(issue);
            results.Items.Add(issue.Message);

            var repair = new PstRepair(results);

            Assert.AreEqual(1, repair.RepairableIssueCount);
        }

        [TestMethod]
        public void ApplyRepairs_AllSucceed_ReturnsCount()
        {
            var results = new ValidationResults();
            int callCount = 0;
            var issue1 = new ValidationIssue
            {
                Message = "issue1",
                RepairAction = i => callCount++
            };
            var issue2 = new ValidationIssue
            {
                Message = "issue2",
                RepairAction = i => callCount++
            };
            results.Issues.Add(issue1);
            results.Issues.Add(issue2);

            var repair = new PstRepair(results);
            int applied = repair.ApplyRepairs();

            Assert.AreEqual(2, applied);
            Assert.AreEqual(2, callCount);
            Assert.AreEqual(2, repair.RepairResults.Count);
            Assert.IsTrue(repair.RepairResults[0].Success);
            Assert.IsTrue(repair.RepairResults[1].Success);
        }

        [TestMethod]
        public void ApplyRepairs_OneThrows_ContinuesOthers()
        {
            var results = new ValidationResults();
            var issue1 = new ValidationIssue
            {
                Message = "will throw",
                RepairAction = i => { throw new InvalidOperationException("boom"); }
            };
            var issue2 = new ValidationIssue
            {
                Message = "will succeed",
                RepairAction = i => { }
            };
            results.Issues.Add(issue1);
            results.Issues.Add(issue2);

            var repair = new PstRepair(results);
            int applied = repair.ApplyRepairs();

            Assert.AreEqual(1, applied);
            Assert.AreEqual(2, repair.RepairResults.Count);
            Assert.IsFalse(repair.RepairResults[0].Success);
            Assert.IsNotNull(repair.RepairResults[0].Error);
            Assert.IsTrue(repair.RepairResults[1].Success);
        }

        [TestMethod]
        public void ApplyRepairs_NoRepairableIssues_ReturnsZero()
        {
            var results = new ValidationResults();
            results.AddError("NDB", "Test", "no repair");

            var repair = new PstRepair(results);
            int applied = repair.ApplyRepairs();

            Assert.AreEqual(0, applied);
            Assert.AreEqual(0, repair.RepairResults.Count);
        }

        [TestMethod]
        public void RepairResult_ToString_Success_IncludesIssue()
        {
            var result = new RepairResult
            {
                Issue = new ValidationIssue(ValidationSeverity.Error, "NDB", "Test", "bad"),
                Success = true
            };

            StringAssert.Contains(result.ToString(), "Repaired");
            StringAssert.Contains(result.ToString(), "bad");
        }

        [TestMethod]
        public void RepairResult_ToString_Failure_IncludesError()
        {
            var result = new RepairResult
            {
                Issue = new ValidationIssue(ValidationSeverity.Error, "NDB", "Test", "bad"),
                Success = false,
                Error = new InvalidOperationException("boom")
            };

            StringAssert.Contains(result.ToString(), "Failed");
            StringAssert.Contains(result.ToString(), "boom");
        }
    }
}