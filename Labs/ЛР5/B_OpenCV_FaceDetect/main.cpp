// Определение лиц на фотографии: класс cv::CascadeClassifier
// и каскад Хаара haarcascade_frontalface_alt2.xml (папка install/etc/haarcascades)
#include <opencv2/objdetect.hpp>
#include <opencv2/highgui.hpp>
#include <opencv2/imgproc.hpp>
#include <iostream>
#include <vector>

#ifdef _WIN32
#include <windows.h>
#endif

using namespace cv;

int main(int argc, char** argv)
{
#ifdef _WIN32
    SetConsoleOutputCP(CP_UTF8);
#endif
    // Пути можно передать аргументами: face_detect <фото> <каскад.xml>
    std::string imagePath = argc > 1 ? argv[1] : "group_photo.jpg";
    std::string cascadePath = argc > 2 ? argv[2] : "haarcascade_frontalface_alt2.xml";

    Mat image = imread(imagePath, IMREAD_COLOR);
    if (image.empty())
    {
        std::cout << "Не удалось открыть изображение: " << imagePath << std::endl;
        return -1;
    }

    CascadeClassifier faceCascade;
    if (!faceCascade.load(cascadePath))
    {
        std::cout << "Не удалось загрузить каскад: " << cascadePath << std::endl;
        return -1;
    }

    imshow("До: исходное изображение", image);

    // Каскад работает с полутоновым изображением; выравнивание гистограммы повышает точность
    Mat gray;
    cvtColor(image, gray, COLOR_BGR2GRAY);
    equalizeHist(gray, gray);

    std::vector<Rect> faces;
    faceCascade.detectMultiScale(gray, faces, 1.1, 2, 0, Size(30, 30));
    std::cout << "Найдено лиц: " << faces.size() << std::endl;

    // Обводим каждое найденное лицо эллипсом
    for (size_t i = 0; i < faces.size(); i++)
    {
        Point center(faces[i].x + faces[i].width / 2, faces[i].y + faces[i].height / 2);
        ellipse(image, center, Size(faces[i].width / 2, faces[i].height / 2),
                0, 0, 360, Scalar(255, 0, 255), 4, 8, 0);
    }

    imshow("После: найденные лица", image);
    imwrite("result_faces.jpg", image);
    waitKey(0);
    return 0;
}
