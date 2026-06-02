-- =============================================
-- Скрипт создания базы данных TRPO
-- Полная схема со всеми таблицами и связями
-- =============================================

-- Создаём базу данных (если не существует)
IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'TRPO')
BEGIN
    CREATE DATABASE TRPO;
END
GO

USE TRPO;
GO

-- =============================================
-- Таблица: ROLES (Роли пользователей)
-- =============================================
CREATE TABLE ROLES (
    ROLE_ID INT IDENTITY(1,1) PRIMARY KEY,
    ROLE_NAME NVARCHAR(50) NOT NULL UNIQUE
);
GO

-- =============================================
-- Таблица: USERS (Пользователи)
-- =============================================
CREATE TABLE USERS (
    USER_ID INT IDENTITY(1,1) PRIMARY KEY,
    LOGIN NVARCHAR(50) NOT NULL UNIQUE,
    PASSWORD NVARCHAR(100) NOT NULL,
    FULL_NAME NVARCHAR(100) NOT NULL,
    POSITION NVARCHAR(50),
    EMAIL NVARCHAR(50) UNIQUE,
    ROLE_ID INT NOT NULL,
    CONSTRAINT FK_USERS_ROLE FOREIGN KEY (ROLE_ID) REFERENCES ROLES(ROLE_ID)
);
GO

-- =============================================
-- Таблица: CLIENT (Клиенты)
-- =============================================
CREATE TABLE CLIENT (
    CLIENT_ID INT IDENTITY(1,1) PRIMARY KEY,
    FULL_NAME NVARCHAR(100) NOT NULL,
    PASPORT NVARCHAR(20) NOT NULL,
    PHONE NVARCHAR(20) NOT NULL
);
GO

-- =============================================
-- Таблица: POLICY_TYPE (Типы полисов)
-- =============================================
CREATE TABLE POLICY_TYPE (
    POLICY_TYPE_ID INT IDENTITY(1,1) PRIMARY KEY,
    TYPE_NAME NVARCHAR(100) NOT NULL,
    CATEGORY NVARCHAR(50),
    BASE_RATE DECIMAL(10, 2)
);
GO

-- =============================================
-- Таблица: POLICY (Полисы)
-- =============================================
CREATE TABLE POLICY (
    POLICY_ID INT IDENTITY(1,1) PRIMARY KEY,
    POLICY_NUMBER NVARCHAR(20) NOT NULL UNIQUE,
    CONCLUSION_DATE DATE,
    START_DATE DATE NOT NULL,
    END_DATE DATE,
    INSURANCE_SUM DECIMAL(12, 2) NOT NULL,
    POLICY_TYPE_ID INT NOT NULL,
    USER_ID INT NOT NULL,
    CLIENT_ID INT NOT NULL,
    CONSTRAINT FK_POLICY_POLICY_TYPE FOREIGN KEY (POLICY_TYPE_ID) REFERENCES POLICY_TYPE(POLICY_TYPE_ID),
    CONSTRAINT FK_POLICY_USERS FOREIGN KEY (USER_ID) REFERENCES USERS(USER_ID),
    CONSTRAINT FK_POLICY_CLIENT FOREIGN KEY (CLIENT_ID) REFERENCES CLIENT(CLIENT_ID)
);
GO

-- =============================================
-- Таблица: TEMPLATE (Шаблоны договоров)
-- =============================================
CREATE TABLE TEMPLATE (
    TEMPLATE_ID INT IDENTITY(1,1) PRIMARY KEY,
    TEMPLATE_NAME NVARCHAR(100) NOT NULL,
    VERSION NVARCHAR(10) NOT NULL
);
GO

-- =============================================
-- Таблица: CONTRACT (Договоры)
-- =============================================
CREATE TABLE CONTRACT (
    CONTRACT_ID INT IDENTITY(1,1) PRIMARY KEY,
    CONTRACT_NUMBER NVARCHAR(20) NOT NULL UNIQUE,
    SIGNING_DATE DATE,
    POLICY_ID INT NOT NULL,
    TEMPLATE_ID INT NOT NULL,
    CONSTRAINT FK_CONTRACT_POLICY FOREIGN KEY (POLICY_ID) REFERENCES POLICY(POLICY_ID),
    CONSTRAINT FK_CONTRACT_TEMPLATE FOREIGN KEY (TEMPLATE_ID) REFERENCES TEMPLATE(TEMPLATE_ID)
);
GO

-- =============================================
-- Таблица: FINANCIAL_TRANSACTION (Финансовые операции)
-- =============================================
CREATE TABLE FINANCIAL_TRANSACTION (
    TRANSACTION_ID INT IDENTITY(1,1) PRIMARY KEY,
    TRANSACTION_TYPE NVARCHAR(20) NOT NULL,
    AMOUNT DECIMAL(12, 2) NOT NULL,
    TRANSACTION_DATE DATE NOT NULL,
    CONTRACT_ID INT NOT NULL,
    CONSTRAINT FK_FINANCIAL_TRANSACTION_CONTRACT FOREIGN KEY (CONTRACT_ID) REFERENCES CONTRACT(CONTRACT_ID)
);
GO

-- =============================================
-- Таблица: INSURANCE_EVENT (Страховые случаи)
-- =============================================
CREATE TABLE INSURANCE_EVENT (
    EVENT_ID INT IDENTITY(1,1) PRIMARY KEY,
    EVENT_DATE DATE NOT NULL,
    DESCRIPTION NVARCHAR(MAX) NOT NULL,
    POLICY_ID INT NOT NULL,
    CONSTRAINT FK_INSURANCE_EVENT_POLICY FOREIGN KEY (POLICY_ID) REFERENCES POLICY(POLICY_ID)
);
GO

-- =============================================
-- Таблица: PAYMENTS (Связь страховых случаев и транзакций)
-- =============================================
CREATE TABLE PAYMENTS (
    EVENT_ID INT NOT NULL,
    TRANSACTION_ID INT NOT NULL,
    CONSTRAINT PK_PAYMENTS PRIMARY KEY (EVENT_ID, TRANSACTION_ID),
    CONSTRAINT FK_PAYMENTS_INSURANCE_EVENT FOREIGN KEY (EVENT_ID) REFERENCES INSURANCE_EVENT(EVENT_ID),
    CONSTRAINT FK_PAYMENTS_FINANCIAL_TRANSACTION FOREIGN KEY (TRANSACTION_ID) REFERENCES FINANCIAL_TRANSACTION(TRANSACTION_ID)
);
GO

-- =============================================
-- Заполнение данными: Роли
-- =============================================
INSERT INTO ROLES (ROLE_NAME) VALUES ('Администратор');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Страховой агент');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Юрист');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Бухгалтер');
INSERT INTO ROLES (ROLE_NAME) VALUES ('Руководитель');
GO

-- =============================================
-- Заполнение данными: Пользователи
-- Все пароли: 123456 (PBKDF2 хеш)
-- =============================================
INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) VALUES 
('admin', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Администратор Системы', 'Администратор', 'admin@insurance.ru', 1);

INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) VALUES 
('agent', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Иванов Иван Иванович', 'Страховой агент', 'agent@insurance.ru', 2);

INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) VALUES 
('lawyer', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Петров Пётр Петрович', 'Юрист', 'lawyer@insurance.ru', 3);

INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) VALUES 
('accountant', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Сидорова Анна Михайловна', 'Бухгалтер', 'accountant@insurance.ru', 4);

INSERT INTO USERS (LOGIN, PASSWORD, FULL_NAME, POSITION, EMAIL, ROLE_ID) VALUES 
('manager', '8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', 'Козлов Дмитрий Сергеевич', 'Руководитель', 'manager@insurance.ru', 5);
GO

-- =============================================
-- Заполнение данными: Тестовые клиенты
-- =============================================
INSERT INTO CLIENT (FULL_NAME, PASPORT, PHONE) VALUES 
('Смирнов Алексей Викторович', '4510 123456', '+7 (901) 111-22-33');

INSERT INTO CLIENT (FULL_NAME, PASPORT, PHONE) VALUES 
('Кузнецова Мария Сергеевна', '4511 654321', '+7 (902) 222-33-44');

INSERT INTO CLIENT (FULL_NAME, PASPORT, PHONE) VALUES 
('Попов Дмитрий Андреевич', '4512 789012', '+7 (903) 333-44-55');

INSERT INTO CLIENT (FULL_NAME, PASPORT, PHONE) VALUES 
('Васильева Елена Игоревна', '4513 345678', '+7 (904) 444-55-66');

INSERT INTO CLIENT (FULL_NAME, PASPORT, PHONE) VALUES 
('Новиков Артём Олегович', '4514 901234', '+7 (905) 555-66-77');
GO

-- =============================================
-- Заполнение данными: Типы полисов
-- =============================================
INSERT INTO POLICY_TYPE (TYPE_NAME, CATEGORY, BASE_RATE) VALUES 
('ОСАГО', 'Автострахование', 5000.00);

INSERT INTO POLICY_TYPE (TYPE_NAME, CATEGORY, BASE_RATE) VALUES 
('КАСКО', 'Автострахование', 15000.00);

INSERT INTO POLICY_TYPE (TYPE_NAME, CATEGORY, BASE_RATE) VALUES 
('Страхование жизни', 'Личное страхование', 8000.00);

INSERT INTO POLICY_TYPE (TYPE_NAME, CATEGORY, BASE_RATE) VALUES 
('Страхование здоровья', 'Личное страхование', 12000.00);

INSERT INTO POLICY_TYPE (TYPE_NAME, CATEGORY, BASE_RATE) VALUES 
('Страхование имущества', 'Имущественное страхование', 10000.00);
GO

-- =============================================
-- Заполнение данными: Полисы
-- =============================================
INSERT INTO POLICY (POLICY_NUMBER, CONCLUSION_DATE, START_DATE, END_DATE, INSURANCE_SUM, POLICY_TYPE_ID, USER_ID, CLIENT_ID) VALUES 
('POL-2024-001', '2024-01-15', '2024-01-15', '2025-01-14', 500000.00, 1, 2, 1);

INSERT INTO POLICY (POLICY_NUMBER, CONCLUSION_DATE, START_DATE, END_DATE, INSURANCE_SUM, POLICY_TYPE_ID, USER_ID, CLIENT_ID) VALUES 
('POL-2024-002', '2024-02-20', '2024-02-20', '2025-02-19', 1500000.00, 2, 2, 2);

INSERT INTO POLICY (POLICY_NUMBER, CONCLUSION_DATE, START_DATE, END_DATE, INSURANCE_SUM, POLICY_TYPE_ID, USER_ID, CLIENT_ID) VALUES 
('POL-2024-003', '2024-03-10', '2024-03-10', '2025-03-09', 2000000.00, 3, 2, 3);

INSERT INTO POLICY (POLICY_NUMBER, CONCLUSION_DATE, START_DATE, END_DATE, INSURANCE_SUM, POLICY_TYPE_ID, USER_ID, CLIENT_ID) VALUES 
('POL-2024-004', '2024-04-05', '2024-04-05', '2025-04-04', 3000000.00, 4, 2, 4);

INSERT INTO POLICY (POLICY_NUMBER, CONCLUSION_DATE, START_DATE, END_DATE, INSURANCE_SUM, POLICY_TYPE_ID, USER_ID, CLIENT_ID) VALUES 
('POL-2024-005', '2024-05-12', '2024-05-12', '2025-05-11', 1000000.00, 5, 2, 5);
GO

-- =============================================
-- Заполнение данными: Шаблоны
-- =============================================
INSERT INTO TEMPLATE (TEMPLATE_NAME, VERSION) VALUES 
('Стандартный договор ОСАГО', '1.0');

INSERT INTO TEMPLATE (TEMPLATE_NAME, VERSION) VALUES 
('Договор КАСКО полный', '2.1');

INSERT INTO TEMPLATE (TEMPLATE_NAME, VERSION) VALUES 
('Договор страхования жизни', '1.5');

INSERT INTO TEMPLATE (TEMPLATE_NAME, VERSION) VALUES 
('Договор страхования здоровья', '1.2');

INSERT INTO TEMPLATE (TEMPLATE_NAME, VERSION) VALUES 
('Договор страхования имущества', '1.0');
GO

-- =============================================
-- Заполнение данными: Договоры
-- =============================================
INSERT INTO CONTRACT (CONTRACT_NUMBER, SIGNING_DATE, POLICY_ID, TEMPLATE_ID) VALUES 
('CTR-2024-001', '2024-01-15', 1, 1);

INSERT INTO CONTRACT (CONTRACT_NUMBER, SIGNING_DATE, POLICY_ID, TEMPLATE_ID) VALUES 
('CTR-2024-002', '2024-02-20', 2, 2);

INSERT INTO CONTRACT (CONTRACT_NUMBER, SIGNING_DATE, POLICY_ID, TEMPLATE_ID) VALUES 
('CTR-2024-003', '2024-03-10', 3, 3);

INSERT INTO CONTRACT (CONTRACT_NUMBER, SIGNING_DATE, POLICY_ID, TEMPLATE_ID) VALUES 
('CTR-2024-004', '2024-04-05', 4, 4);

INSERT INTO CONTRACT (CONTRACT_NUMBER, SIGNING_DATE, POLICY_ID, TEMPLATE_ID) VALUES 
('CTR-2024-005', '2024-05-12', 5, 5);
GO

-- =============================================
-- Заполнение данными: Финансовые операции
-- =============================================
INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Приход', 15000.00, '2024-01-15', 1);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Приход', 45000.00, '2024-02-20', 2);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Приход', 60000.00, '2024-03-10', 3);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Приход', 90000.00, '2024-04-05', 4);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Приход', 30000.00, '2024-05-12', 5);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Расход', 5000.00, '2024-06-01', 1);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Расход', 15000.00, '2024-07-15', 2);

INSERT INTO FINANCIAL_TRANSACTION (TRANSACTION_TYPE, AMOUNT, TRANSACTION_DATE, CONTRACT_ID) VALUES 
('Расход', 20000.00, '2024-08-20', 3);
GO

-- =============================================
-- Заполнение данными: Страховые случаи
-- =============================================
INSERT INTO INSURANCE_EVENT (EVENT_DATE, DESCRIPTION, POLICY_ID) VALUES 
('2024-03-15', 'ДТП с повреждением автомобиля', 1);

INSERT INTO INSURANCE_EVENT (EVENT_DATE, DESCRIPTION, POLICY_ID) VALUES 
('2024-06-20', 'Угон автомобиля', 2);

INSERT INTO INSURANCE_EVENT (EVENT_DATE, DESCRIPTION, POLICY_ID) VALUES 
('2024-09-10', 'Травма на производстве', 3);
GO

-- =============================================
-- Сводка созданных учётных записей:
-- =============================================
-- admin      / 123456  → Администратор (все разделы)
-- agent      / 123456  → Страховой агент (полисы, типы, договоры, шаблоны)
-- lawyer     / 123456  → Юрист (клиенты, договоры, шаблоны)
-- accountant / 123456  → Бухгалтер (финансовые отчеты)
-- manager    / 123456  → Руководитель (отчеты для аналитики)
-- =============================================

PRINT 'База данных TRPO успешно создана и заполнена тестовыми данными!';
GO
