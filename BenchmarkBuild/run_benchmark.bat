@echo off
REM run_benchmark.bat
REM Lanza los 10 experimentos del benchmark secuencialmente.
REM Cada experimento cierra la aplicacion al terminar (quitOnFinish debe estar activo).
REM
REM INSTRUCCIONES:
REM 1. Cambia BUILD_EXE por la ruta a tu ejecutable de Unity.
REM 2. Asegurate de que quitOnFinish = true en el Inspector antes de hacer el Build.
REM 3. Coloca este .bat en la misma carpeta que el ejecutable, o ajusta la ruta.
REM 4. Ejecuta este archivo como administrador o desde una terminal normal.

set BUILD_EXE=SurvivalShooterWhenDo.exe

echo ========================================
echo  BENCHMARK GameRule vs C# nativo
echo ========================================
echo.

echo [1/10] NativeActor - 10 actores
start /wait "" "%BUILD_EXE%" -mode NativeActor -actorCount 10
echo Listo.

echo [2/10] GameRule - 10 actores
start /wait "" "%BUILD_EXE%" -mode GameRule -actorCount 10
echo Listo.

echo [3/10] NativeActor - 50 actores
start /wait "" "%BUILD_EXE%" -mode NativeActor -actorCount 50
echo Listo.

echo [4/10] GameRule - 50 actores
start /wait "" "%BUILD_EXE%" -mode GameRule -actorCount 50
echo Listo.

echo [5/10] NativeActor - 100 actores
start /wait "" "%BUILD_EXE%" -mode NativeActor -actorCount 100
echo Listo.

echo [6/10] GameRule - 100 actores
start /wait "" "%BUILD_EXE%" -mode GameRule -actorCount 100
echo Listo.

echo [7/10] NativeActor - 200 actores
start /wait "" "%BUILD_EXE%" -mode NativeActor -actorCount 200
echo Listo.

echo [8/10] GameRule - 200 actores
start /wait "" "%BUILD_EXE%" -mode GameRule -actorCount 200
echo Listo.

echo [9/10] NativeActor - 500 actores
start /wait "" "%BUILD_EXE%" -mode NativeActor -actorCount 500
echo Listo.

echo [10/10] GameRule - 500 actores
start /wait "" "%BUILD_EXE%" -mode GameRule -actorCount 500
echo Listo.

echo.
echo ========================================
echo  Todos los experimentos completados.
echo  CSVs guardados en:
echo  %%APPDATA%%\..\LocalLow\<Company>\<Product>\
echo ========================================
pause
