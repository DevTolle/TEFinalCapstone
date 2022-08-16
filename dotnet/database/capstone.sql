USE master
GO

-- Drop database if it exists
IF DB_ID('final_capstone') IS NOT NULL
BEGIN
	ALTER DATABASE final_capstone SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
	DROP DATABASE final_capstone;
END

CREATE DATABASE final_capstone
GO

USE final_capstone
GO

-- Create Tables
CREATE TABLE users (
	user_id int IDENTITY(1,1) NOT NULL,
	username varchar(50) NOT NULL,
	password_hash varchar(200) NOT NULL,
	salt varchar(200) NOT NULL,
	user_role varchar(50) NOT NULL
	CONSTRAINT PK_user PRIMARY KEY (user_id)
)
CREATE TABLE deck (
	deck_id int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	deck_name nvarchar(50) NOT NULL,
	user_id int NOT NULL,
	FOREIGN KEY (user_id) REFERENCES users (user_id)
)
CREATE TABLE card (
	card_id int IDENTITY(1,1) PRIMARY KEY NOT NULL,
	question nvarchar(100) NOT NULL,
	answer nvarchar(150) NOT NULL,
	deck_id int NOT NULL,
	keywords nvarchar(200) DEFAULT '',
	FOREIGN KEY (deck_id) REFERENCES deck (deck_id)
)

-- Populate default data for testing: user and admin with password of 'password'
-- These values should not be kept when going to Production
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('user','Jg45HuwT7PZkfuKTz6IB90CtWY4=','LHxP4Xh7bN0=','user');
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('admin','YhyGVQ+Ch69n4JMBncM4lNF/i9s=', 'Ar/aB2thQTI=','admin');
INSERT INTO deck (deck_name, user_id) VALUES ('User Deck', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('User Deck 2', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('Admin Deck', 2);
INSERT INTO deck (deck_name, user_id) VALUES ('Another Deck', 2);
INSERT INTO deck (deck_name, user_id) VALUES ('Out of order Deck', 1);
INSERT INTO card (answer, deck_id, question) VALUES ('Appropriate answer', 1, 'Question 1');
INSERT INTO card (answer, deck_id, question) VALUES ('This is working', 1, 'Question 2');
INSERT INTO card (answer, deck_id, question) VALUES ('Another answer', 2, 'Another Question');
INSERT INTO card (answer, deck_id, question) VALUES ('This is an admins answer', 3, 'This is an admins Question');
INSERT INTO card (answer, deck_id, question) VALUES ('Batman', 5, 'What man?');
INSERT INTO card (answer, deck_id, question) VALUES ('I''m not', 4, 'Why are you nervous?');
INSERT INTO card (answer, deck_id, question, keywords) VALUES ('Bob', 5, 'What is your name, Matt?', 'data structure, dictionary, OOP, Ploymorphism');


SELECT * from card