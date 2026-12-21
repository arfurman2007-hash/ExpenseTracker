# Приложение распознавания лиц на фотографии с помощью OpenCV (CascadeClassifier)
cmake_minimum_required(VERSION 3.10)
project(face_detect LANGUAGES CXX)
set(CMAKE_CXX_STANDARD 17)
if(MSVC)
    add_compile_options(/utf-8)
endif()

# OpenCV_DIR — папка сборки/установки OpenCV, где лежит OpenCVConfig.cmake.
# Пример для Windows: cmake -DOpenCV_DIR=D:/opencv_build/install ..
find_package(OpenCV REQUIRED)
message(STATUS "Найдена OpenCV версии ${OpenCV_VERSION}")

add_executable(face_detect main.cpp)
target_include_directories(face_detect PRIVATE ${OpenCV_INCLUDE_DIRS})
target_link_libraries(face_detect ${OpenCV_LIBS})
