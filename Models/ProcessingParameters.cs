using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoughTransform.Models
{
    /// <summary>
    /// Represents the parameters for image processing.
    /// </summary>
    internal class ProcessingParameters
    {
        public LibraryType LibraryType { get; set; } // The type of library to use for processing (C++, Assembly, or Both)
        public int ThreadCount { get; set; } // The number of threads to use for processing
        public int SobelThreshold { get; set; } // The threshold value for the Sobel edge detection algorithm
        public int HoughThreshold { get; set; } // The threshold value for the Hough transform algorithm

        /// <summary>
        /// Initializes a new instance of the <see cref="ProcessingParameters"/> class.
        /// </summary>
        /// <param name="library">The type of library to use for processing.</param>
        /// <param name="threads">The number of threads to use for processing.</param>
        /// <param name="SThreshold">The threshold value for the Sobel edge detection algorithm.</param>
        /// <param name="HThreshold">The threshold value for the Hough transform algorithm.</param>
        public ProcessingParameters(LibraryType library, int threads, int SThreshold, int HThreshold)
        {
            LibraryType = library;
            ThreadCount = threads;
            SobelThreshold = SThreshold;
            HoughThreshold = HThreshold;
        }
    }
}
