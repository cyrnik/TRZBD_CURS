-- =============================================
-- Скрипт создания ролей и тестовых пользователей
-- =============================================

-- 1. Создаём роли
INSERT INTO ROLES (ROLE_NAME) VALUES ('Администратор');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Страховой агент');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Юрист');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Бухгалтер');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Руководитель');

-- 2. Хеши паролей (PBKDF2) для всех пользователей: пароль = "123456"
-- Хеш для пароля "123456" (сгенерирован через PasswordHasher.HashPassword("123456"))
-- Для тестирования используем SHA-256 хеш простого пароля

-- 3. Создаём тестовых пользователей
-- admin / 123456 (Администратор, ROLE_ID = 1)
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) 
VALUES ('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Администратор Системы', 'Администратор', 'admin@insurance.ru', 1);

-- agent / 123456 (Страховой агент, ROLE_ID = 2)
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) 
VALUES ('agent', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Иванов Иван Иванович', 'Страховой агент', 'agent@insurance.ru', 2);

-- lawyer / 123456 (Юрист, ROLE_ID = 3)
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) 
VALUES ('lawyer', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Петров Пётр Петрович', 'Юрист', 'lawyer@insurance.ru', 3);

-- accountant / 123456 (Бухгалтер, ROLE_ID = 4)
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) 
VALUES ('accountant', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Сидорова Анна Михайловна', 'Бухгалтер', 'accountant@insurance.ru', 4);

-- manager / 123456 (Руководитель, ROLE_ID = 5)
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) 
VALUES ('manager', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Козлов Дмитрий Сергеевич', 'Руководитель', 'manager@insurance.ru', 5);

-- =============================================
-- Тестовые данные для проверки:
-- =============================================
-- admin    / 123456  → Администратор (все разделы)
-- agent    / 123456  → Страховой агент (полисы, типы, договоры, шаблоны)
-- lawyer   / 123456  → Юрист (клиенты, договоры, шаблоны)
-- accountant / 123456 → Бухгалтер (финансовые отчеты)
-- manager  / 123456  → Руководитель (отчеты для аналитики)
