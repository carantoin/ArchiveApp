using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using ArchiveApp;

namespace ArchiveApp.Tests
{
    [TestClass]
    public class ArchiveTests
    {
        [TestMethod]
        public void CalculateCompressedSize_NormalValues_ReturnsCorrectSize()
        {
            Archive archive = new Archive(100.0);
            double expected = 50.0;
            double actual = archive.CalculateCompressedSize(2.0);
            Assert.AreEqual(expected, actual, 0.001);
        }

        [TestMethod]
        public void CalculateCompressionPercentage_NormalValues_ReturnsCorrectPercentage()
        {
            Archive archive = new Archive(200.0);
            double expected = 25.0;
            double actual = archive.CalculateCompressionPercentage(4.0);
            Assert.AreEqual(expected, actual, 0.001);
        }

        [TestMethod]
        public void ConvertToKB_NormalValue_ReturnsCorrectKilobytes()
        {
            Archive archive = new Archive(5.5);
            double expected = 5632.0;
            double actual = archive.ConvertToKB();
            Assert.AreEqual(expected, actual, 0.001);
        }

        [TestMethod]
        public void AllOperations_ZeroFileSize_ReturnsZero()
        {
            Archive archive = new Archive(0.0);
            Assert.AreEqual(0, archive.CalculateCompressedSize(5.0));
            Assert.AreEqual(0, archive.CalculateCompressionPercentage(5.0));
            Assert.AreEqual(0, archive.ConvertToKB());
        }

        [TestMethod]
        public void Constructor_NegativeFileSize_ThrowsArgumentException()
        {
            Assert.ThrowsException<ArgumentException>(() => new Archive(-10.0));
        }

        [TestMethod]
        public void CalculateCompressedSize_ZeroCompressionRatio_ThrowsArgumentException()
        {
            Archive archive = new Archive(100.0);
            Assert.ThrowsException<ArgumentException>(() => archive.CalculateCompressedSize(0.0));
        }

        [TestMethod]
        public void CalculateCompressedSize_NegativeCompressionRatio_ThrowsArgumentException()
        {
            Archive archive = new Archive(100.0);
            Assert.ThrowsException<ArgumentException>(() => archive.CalculateCompressedSize(-2.0));
        }

        [TestMethod]
        public void CalculateCompressionPercentage_ZeroCompressionRatio_ThrowsArgumentException()
        {
            Archive archive = new Archive(100.0);
            Assert.ThrowsException<ArgumentException>(() => archive.CalculateCompressionPercentage(0.0));
        }

        [TestMethod]
        public void MultipleOperations_ComplexScenario_AllCalculationsCorrect()
        {
            Archive archive = new Archive(150.0);
            double compressedSize = archive.CalculateCompressedSize(3.0);
            double percentage = archive.CalculateCompressionPercentage(3.0);
            double sizeInKB = archive.ConvertToKB();
            Assert.AreEqual(50.0, compressedSize, 0.001);
            Assert.AreEqual(33.333, percentage, 0.001);
            Assert.AreEqual(153600.0, sizeInKB, 0.001);
        }

        [TestMethod]
        public void FractionalNumbers_PreciseCalculations_ReturnsCorrectResults()
        {
            Archive archive = new Archive(12.75);
            double compressedSize = archive.CalculateCompressedSize(1.5);
            double sizeInKB = archive.ConvertToKB();
            Assert.AreEqual(8.5, compressedSize, 0.001);
            Assert.AreEqual(13056.0, sizeInKB, 0.001);
        }

        [TestMethod]
        public void HighCompressionRatio_LargeFile_ReturnsSmallCompressedSize()
        {
            Archive archive = new Archive(500.0);
            double compressedSize = archive.CalculateCompressedSize(10.0);
            double percentage = archive.CalculateCompressionPercentage(10.0);
            Assert.AreEqual(50.0, compressedSize, 0.001);
            Assert.AreEqual(10.0, percentage, 0.001);
        }

        [TestMethod]
        public void SmallCompressionRatio_LessThanOne_ReturnsLargerSize()
        {
            Archive archive = new Archive(50.0);
            double compressedSize = archive.CalculateCompressedSize(0.5);
            double percentage = archive.CalculateCompressionPercentage(0.5);
            Assert.AreEqual(100.0, compressedSize, 0.001);
            Assert.AreEqual(200.0, percentage, 0.001);
        }

        [TestMethod]
        public void VeryLargeFileSize_ExtremeValue_CalculationsCorrect()
        {
            Archive archive = new Archive(1000000.0);
            double compressedSize = archive.CalculateCompressedSize(2.0);
            double sizeInKB = archive.ConvertToKB();
            Assert.AreEqual(500000.0, compressedSize, 0.001);
            Assert.AreEqual(1024000000.0, sizeInKB, 0.001);
        }
    }
}