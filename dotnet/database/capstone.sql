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
	question nvarchar(250) NOT NULL,
	answer nvarchar(250) NOT NULL,
	deck_id int NOT NULL,
	keywords nvarchar(200) DEFAULT '',
	FOREIGN KEY (deck_id) REFERENCES deck (deck_id)
)

-- Populate default data for testing: user and admin with password of 'password'
-- These values should not be kept when going to Production
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('user','Jg45HuwT7PZkfuKTz6IB90CtWY4=','LHxP4Xh7bN0=','user');
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('admin','YhyGVQ+Ch69n4JMBncM4lNF/i9s=', 'Ar/aB2thQTI=','admin');

INSERT INTO deck (deck_name, user_id) VALUES ('Technical Interview Deck', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('Tech Elevator Deck', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('Facts about SQL', 1);

INSERT INTO card (deck_id, question, answer) VALUES (1, 'What does OOP stand for?', 'Object Oriented Programming.');
INSERT INTO card (deck_id, question, answer) VALUES (1, 'What are the principles of OOP?', 'Encapsulation, Inheritance, Polymorphism.');
INSERT INTO card (deck_id, question, answer) VALUES (1, 'What are the difference between overide and overload in a method?', 
														'Overide is customizing a method in a child class whereas overload is making multiple versions of a method.');
INSERT INTO card (deck_id, question, answer) VALUES (1, 'What does MVC stand for?', 'Model, View, Controller.');


INSERT INTO card (deck_id, question, answer) VALUES (2, 'What cohort did Team November attend?', 'CBUS17 C#/.NET.');
INSERT INTO card (deck_id, question, answer) VALUES (2, 'Who were the instructors?', 'John Fulton, Matt Eland');
INSERT INTO card (deck_id, question, answer) VALUES (2, 'How long was TE bootcamp?', '14 weeks.');
INSERT INTO card (deck_id, question, answer) VALUES (2, 'What day is the graduation day?', 'August 19th.');

INSERT INTO card (deck_id, question, answer) VALUES (3, 'What are the difference between the inner and outer joins?', 'Inner joins used for common data and outer joins used for uncommon data');
INSERT INTO card (deck_id, question, answer) VALUES (3, 'How do you insert data into tables in SQL?', 'Use "INSERT INTO" and "VALUES" statements.');
INSERT INTO card (deck_id, question, answer) VALUES (3, 'How do you update data in SQL', 'Use "UPDATE" statement.');
INSERT INTO card (deck_id, question, answer) VALUES (3, 'What is the purpose of "ROLLBACK" statement?', 'Used to undo changes as a safety net.');


SELECT * FROM card
