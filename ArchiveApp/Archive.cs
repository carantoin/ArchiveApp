using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System;

namespace ArchiveApp
{
    public class Archive
    {
        private double fileSizeMB;

        public double FileSizeMB
        {
            get { return fileSizeMB; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("File size cannot be negative", nameof(fileSizeMB));
                fileSizeMB = value;
            }
        }

        public Archive(double fileSizeMB)
        {
            FileSizeMB = fileSizeMB;
        }

        public double CalculateCompressedSize(double compressionRatio)
        {
            if (compressionRatio <= 0)
                throw new ArgumentException("Compression ratio must be greater than 0", nameof(compressionRatio));

            return FileSizeMB / compressionRatio;
        }

        public double CalculateCompressionPercentage(double compressionRatio)
        {
            if (compressionRatio <= 0)
                throw new ArgumentException("Compression ratio must be greater than 0", nameof(compressionRatio));

            double compressedSize = CalculateCompressedSize(compressionRatio);
            return (compressedSize / FileSizeMB) * 100;
        }

        public double ConvertToKB()
        {
            return FileSizeMB * 1024;
        }
    }
}