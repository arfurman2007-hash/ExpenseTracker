#ifndef COMPLEX_NUMBER_H
#define COMPLEX_NUMBER_H

#include <string>

// Комплексное число z = a + b*i, где a - вещественная часть, b - мнимая часть
struct ComplexNumber
{
    double re;  // вещественная часть Re z
    double im;  // мнимая часть Im z
};

// Создание комплексного числа
ComplexNumber MakeComplex(double re, double im);

// z1 + z2 = (a1 + a2) + (b1 + b2)i
ComplexNumber Add(const ComplexNumber& z1, const ComplexNumber& z2);

// z1 - z2 = (a1 - a2) + (b1 - b2)i
ComplexNumber Subtract(const ComplexNumber& z1, const ComplexNumber& z2);

// z1 * z2 = (a1*a2 - b1*b2) + (a1*b2 + a2*b1)i
ComplexNumber Multiply(const ComplexNumber& z1, const ComplexNumber& z2);

// z1 / z2 = ((a1*a2 + b1*b2) + (a2*b1 - a1*b2)i) / (a2^2 + b2^2)
// При z2 = 0 генерируется исключение std::invalid_argument
ComplexNumber Divide(const ComplexNumber& z1, const ComplexNumber& z2);

// Строковое представление числа в виде "a + bi"
std::string ToString(const ComplexNumber& z);

#endif
