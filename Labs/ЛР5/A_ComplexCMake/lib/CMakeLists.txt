# Проект верхнего уровня: библиотека комплексных чисел + демонстрационное приложение
cmake_minimum_required(VERSION 3.10)
project(complex_numbers VERSION 1.0.0 LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# Исходники в UTF-8: для компилятора MSVC (Visual Studio) включаем ключ /utf-8
if(MSVC)
    add_compile_options(/utf-8)
endif()

message(STATUS "Сборка проекта ${PROJECT_NAME}, версия ${PROJECT_VERSION}")

add_subdirectory(complex_lib)
add_subdirectory(complex_demo)
