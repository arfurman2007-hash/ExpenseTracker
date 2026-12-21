#include <iostream>
#include <stdexcept>
#include "complex_number.h"

#ifdef _WIN32
#include <windows.h>
#endif

int main()
{
#ifdef _WIN32
    SetConsoleOutputCP(CP_UTF8);  // корректный вывод кириллицы в консоли Windows
#endif
    ComplexNumber z1 = MakeComplex(3, 2);   // z1 = 3 + 2i
    ComplexNumber z2 = MakeComplex(1, -4);  // z2 = 1 - 4i

    std::cout << "z1 = " << ToString(z1) << std::endl;
    std::cout << "z2 = " << ToString(z2) << std::endl;
    std::cout << "z1 + z2 = " << ToString(Add(z1, z2)) << std::endl;
    std::cout << "z1 - z2 = " << ToString(Subtract(z1, z2)) << std::endl;
    std::cout << "z1 * z2 = " << ToString(Multiply(z1, z2)) << std::endl;
    std::cout << "z1 / z2 = " << ToString(Divide(z1, z2)) << std::endl;

    // Проверка обработки исключительной ситуации (деление на ноль)
    try
    {
        Divide(z1, MakeComplex(0, 0));
    }
    catch (const std::invalid_argument& ex)
    {
        std::cout << "Ошибка: " << ex.what() << std::endl;
    }
    return 0;
}
