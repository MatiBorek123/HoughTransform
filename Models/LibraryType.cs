using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HoughTransform.Models
{
    /// <summary>
    /// Represents the type of library to use for image processing.
    /// </summary>
    enum LibraryType
    {
        C, // C++
        ASM, // Assembly
        Both // C++ and Assembly
    }
}
