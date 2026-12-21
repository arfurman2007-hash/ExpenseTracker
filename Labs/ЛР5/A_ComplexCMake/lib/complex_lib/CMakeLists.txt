# Статическая библиотека для работы с комплексными числами
add_library(complex_lib STATIC
    complex_number.cpp
    complex_number.h)
# Каталог с заголовком становится доступен всем, кто подключает библиотеку
target_include_directories(complex_lib PUBLIC ${CMAKE_CURRENT_SOURCE_DIR})
