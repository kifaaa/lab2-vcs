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
                powershell 'dotnet restore LoggingSystem.slnx'
            }
        }
        stage('Lint') {
            steps {
                echo 'Статический анализ (dotnet format, мягкий режим)...'
                powershell 'dotnet format LoggingSystem.slnx --verify-no-changes; if ($LASTEXITCODE -ne 0) { exit 0 }'
            }
        }
        stage('Test') {
            steps {
                echo 'Сборка и запуск тестов...'
                powershell 'dotnet build LoggingSystem.slnx --configuration Release --no-restore'
                powershell 'dotnet test LoggingSystem.slnx --configuration Release --no-build --verbosity normal'
            }
        }
        stage('Archive') {
            steps {
                echo 'Сохранение артефакта...'
                powershell '''
                    New-Item -ItemType Directory -Force -Path artifacts | Out-Null
                    "Build $env:BUILD_NUMBER" | Set-Content -Path artifacts/build.txt -Encoding UTF8
                '''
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
