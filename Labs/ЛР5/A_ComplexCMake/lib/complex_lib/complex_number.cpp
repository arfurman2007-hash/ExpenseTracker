#include "complex_number.h"

#include <sstream>
#include <stdexcept>
#include <cmath>

ComplexNumber MakeComplex(double re, double im)
{
    return ComplexNumber{ re, im };
}

ComplexNumber Add(const ComplexNumber& z1, const ComplexNumber& z2)
{
    return ComplexNumber{ z1.re + z2.re, z1.im + z2.im };
}

ComplexNumber Subtract(const ComplexNumber& z1, const ComplexNumber& z2)
{
    return ComplexNumber{ z1.re - z2.re, z1.im - z2.im };
}

ComplexNumber Multiply(const ComplexNumber& z1, const ComplexNumber& z2)
{
    return ComplexNumber{ z1.re * z2.re - z1.im * z2.im,
                          z1.re * z2.im + z2.re * z1.im };
}

ComplexNumber Divide(const ComplexNumber& z1, const ComplexNumber& z2)
{
    const double denominator = z2.re * z2.re + z2.im * z2.im;
    if (denominator == 0.0)
    {
        throw std::invalid_argument("Деление на комплексный ноль");
    }
    return ComplexNumber{ (z1.re * z2.re + z1.im * z2.im) / denominator,
                          (z2.re * z1.im - z1.re * z2.im) / denominator };
}

std::string ToString(const ComplexNumber& z)
{
    std::ostringstream out;
    out << z.re << (z.im < 0 ? " - " : " + ") << std::fabs(z.im) << "i";
    return out.str();
}
