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
	FOREIGN KEY (deck_id) REFERENCES deck (deck_id)
)

-- Populate default data for testing: user and admin with password of 'password'
-- These values should not be kept when going to Production
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('user','Jg45HuwT7PZkfuKTz6IB90CtWY4=','LHxP4Xh7bN0=','user');
INSERT INTO users (username, password_hash, salt, user_role) VALUES ('admin','YhyGVQ+Ch69n4JMBncM4lNF/i9s=', 'Ar/aB2thQTI=','admin');
INSERT INTO deck (deck_name, user_id) VALUES ('MyDeck', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('Mohammed''s Deck', 1);
INSERT INTO deck (deck_name, user_id) VALUES ('Admin Deck', 2);
INSERT INTO deck (deck_name, user_id) VALUES ('Another Deck', 2);
INSERT INTO card (answer, deck_id, question) VALUES ('Did you know Matt has a caffeine addiction?', 1, 'Bob''s Burgers');
INSERT INTO card (answer, deck_id, question) VALUES ('We are terrible at programming', 1, 'Programmer Tears');
INSERT INTO card (answer, deck_id, question) VALUES ('As much as a woodchuck would chuck wood', 2, 'How much');
INSERT INTO card (answer, deck_id, question) VALUES ('What', 3, 'why');


GO

SELECT c.card_id, c.question, c.answer, c.deck_id FROM card c WHERE deck_id = 1;
GO

select d.deck_id, c.question, c.answer FROM card c INNER JOIN deck d ON d.deck_id = c.deck_id WHERE d.user_id = 1
