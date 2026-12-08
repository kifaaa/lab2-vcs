pipeline {
    agent any
    environment {
        PROJECT_NAME = 'lab2-vcs'
        DOTNET_VERSION = '10.0'
    }
    stages {
        stage('Checkout') {
            steps {
                echo "Клонирование проекта ${env.PROJECT_NAME}..."
                checkout scm
            }
        }
        stage('Setup') {
            steps {
                echo 'Восстановление зависимостей...'
                bat 'dotnet restore LoggingSystem.slnx'
            }
        }
        stage('Lint') {
            steps {
                echo 'Статический анализ (dotnet format, мягкий режим как || true в методичке)...'
                bat 'dotnet format LoggingSystem.slnx --verify-no-changes || exit /b 0'
            }
        }
        stage('Test') {
            steps {
                echo 'Сборка и запуск тестов...'
                bat 'dotnet build LoggingSystem.slnx --configuration Release --no-restore'
                bat 'dotnet test LoggingSystem.slnx --configuration Release --no-build --verbosity normal'
            }
        }
        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                bat 'if not exist artifacts mkdir artifacts'
                bat 'echo Build %BUILD_NUMBER%> artifacts\\build.txt'
                archiveArtifacts artifacts: 'artifacts/**', allowEmptyArchive: true
            }
        }
    }
    post {
        always {
            echo "Pipeline завершён. Номер сборки: ${env.BUILD_NUMBER}"
        }
        success {
            echo 'Все этапы прошли успешно!'
        }
        failure {
            echo 'Один из этапов завершился с ошибкой'
        }
    }
}
