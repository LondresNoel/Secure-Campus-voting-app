-- MariaDB dump 10.19  Distrib 10.4.32-MariaDB, for Win64 (AMD64)
--
-- Host: 192.168.73.1    Database: secure_campus_voting
-- ------------------------------------------------------
-- Server version	10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Current Database: `secure_campus_voting`
--

CREATE DATABASE /*!32312 IF NOT EXISTS*/ `secure_campus_voting` /*!40100 DEFAULT CHARACTER SET utf8mb4 COLLATE utf8mb4_general_ci */;

USE `secure_campus_voting`;

--
-- Table structure for table `admin_account_appeals`
--

DROP TABLE IF EXISTS `admin_account_appeals`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `admin_account_appeals` (
  `appeal_id` int(11) NOT NULL AUTO_INCREMENT,
  `user_id` int(11) NOT NULL,
  `username` varchar(50) NOT NULL,
  `role` varchar(30) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `appeal_reason` text NOT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'Pending',
  `submitted_at` datetime NOT NULL DEFAULT current_timestamp(),
  `reviewed_at` datetime DEFAULT NULL,
  `reviewed_by` varchar(100) DEFAULT NULL,
  `reviewer_note` text DEFAULT NULL,
  PRIMARY KEY (`appeal_id`),
  UNIQUE KEY `uq_pending_appeal` (`user_id`,`status`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `admin_account_appeals`
--

LOCK TABLES `admin_account_appeals` WRITE;
/*!40000 ALTER TABLE `admin_account_appeals` DISABLE KEYS */;
INSERT INTO `admin_account_appeals` VALUES (2,5,'Admin1','Admin','Adviser','I spam with wrong password testing testing','Approved','2026-06-29 20:38:27','2026-06-29 20:40:28','SuperAdmin','Sus');
/*!40000 ALTER TABLE `admin_account_appeals` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `audit_logs`
--

DROP TABLE IF EXISTS `audit_logs`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `audit_logs` (
  `log_id` int(11) NOT NULL AUTO_INCREMENT,
  `action` varchar(255) NOT NULL,
  `log_date` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`log_id`)
) ENGINE=InnoDB AUTO_INCREMENT=159 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `audit_logs`
--

LOCK TABLES `audit_logs` WRITE;
/*!40000 ALTER TABLE `audit_logs` DISABLE KEYS */;
INSERT INTO `audit_logs` VALUES (88,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 18:15:20'),(89,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 18:32:03'),(90,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 20:09:17'),(91,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 20:20:13'),(92,'Added student voter: 100','2026-06-27 20:20:48'),(93,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 20:27:50'),(94,'REGISTRATION_CODE_REQUESTED: Student ID 100','2026-06-27 20:28:40'),(95,'EMAIL_CODE_SENT: REGISTRATION for Student ID 100','2026-06-27 20:28:49'),(96,'Student registered account with email verification: 100','2026-06-27 20:29:56'),(97,'STUDENT_LOGIN_SUCCESS: 100','2026-06-27 20:30:14'),(98,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 21:01:23'),(99,'PASSWORD_RESET_CODE_REQUESTED: Student ID 100','2026-06-27 21:01:48'),(100,'EMAIL_CODE_SENT: PASSWORD_RESET for Student ID 100','2026-06-27 21:01:58'),(101,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 21:32:36'),(102,'DATABASE_BACKUP_CREATED: C:\\Users\\Noel\\Desktop\\secure_campus_voting.sql','2026-06-27 21:33:05'),(103,'DATABASE_BACKUP_CREATED: C:\\Users\\Noel\\Desktop\\123.sql','2026-06-27 21:33:31'),(104,'LOGIN_FAILED: Unknown user or wrong role - superadmin','2026-06-27 21:46:00'),(105,'LOGIN_FAILED: Unknown user or wrong role - superadmin','2026-06-27 21:46:05'),(106,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 21:46:10'),(107,'DATABASE_BACKUP_CREATED: C:\\Users\\Noel\\Desktop\\Files for sir Rivas\\CampusVoting\\secure_campus_voting.sql','2026-06-27 21:47:26'),(108,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 22:10:28'),(109,'ROLE_PERMISSIONS_UPDATED: Admin','2026-06-27 22:11:09'),(110,'Added new Admin account: Admin1','2026-06-27 22:11:50'),(111,'LOGIN_SUCCESS: Admin - Admin1','2026-06-27 22:12:11'),(112,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 22:12:41'),(113,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 22:29:29'),(114,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 22:37:10'),(115,'ROLE_PERMISSIONS_UPDATED: SuperAdmin/Admin/Student','2026-06-27 22:37:34'),(116,'LOGIN_SUCCESS: Admin - Admin1','2026-06-27 22:37:58'),(117,'LOGIN_SUCCESS: Admin - Admin1','2026-06-27 22:42:20'),(118,'LOGIN_SUCCESS: Admin - Admin1','2026-06-27 22:52:02'),(119,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 22:52:38'),(120,'ROLE_PERMISSIONS_UPDATED: SuperAdmin/Admin/Student','2026-06-27 22:53:14'),(121,'LOGIN_SUCCESS: Admin - Admin1','2026-06-27 22:53:31'),(122,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 23:03:22'),(123,'STUDENT_LOGIN_SUCCESS: 100','2026-06-27 23:24:05'),(124,'STUDENT_LOGIN_SUCCESS: 100','2026-06-27 23:24:28'),(125,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-27 23:24:56'),(126,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 16:38:02'),(127,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 17:03:13'),(128,'Disabled admin account ID: 5 username: Admin1','2026-06-29 17:03:31'),(129,'DISABLED_ACCOUNT_LOGIN_ATTEMPT: Admin - Admin1','2026-06-29 17:04:17'),(130,'DISABLED_ACCOUNT_LOGIN_ATTEMPT: Admin - Admin1','2026-06-29 17:06:49'),(131,'ADMIN_APPEAL_SUBMITTED: Admin1','2026-06-29 17:07:04'),(132,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 17:07:20'),(133,'LOGIN_FAILED: Wrong password - superadmin','2026-06-29 17:12:44'),(134,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 17:12:52'),(135,'ADMIN_APPEAL_APPROVED: Admin1','2026-06-29 17:13:30'),(136,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 17:22:33'),(137,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 17:27:08'),(138,'LOGIN_FAILED: Wrong Admin password - Admin1 Attempt 1/6','2026-06-29 20:30:44'),(139,'LOGIN_FAILED: Wrong Admin password - Admin1 Attempt 2/6','2026-06-29 20:30:53'),(140,'LOGIN_FAILED: Wrong Admin password - Admin1 Attempt 3/6','2026-06-29 20:30:56'),(141,'LOGIN_FAILED: Wrong Admin password - Admin1 Attempt 4/6','2026-06-29 20:30:58'),(142,'ADMIN_AUTO_DISABLED_AFTER_6_FAILED_ATTEMPTS: Admin1','2026-06-29 20:31:00'),(143,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 20:31:22'),(144,'DISABLED_ACCOUNT_LOGIN_ATTEMPT: Admin - Admin1','2026-06-29 20:37:56'),(145,'ADMIN_APPEAL_SUBMITTED: Admin1','2026-06-29 20:38:27'),(146,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 20:38:42'),(147,'ADMIN_APPEAL_APPROVED: Admin1','2026-06-29 20:40:28'),(148,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 20:42:20'),(149,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 20:53:22'),(150,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 20:58:27'),(151,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:13:44'),(152,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:29:58'),(153,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:40:18'),(154,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:48:15'),(155,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:52:15'),(156,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 21:58:22'),(157,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 22:04:56'),(158,'LOGIN_SUCCESS: SuperAdmin - superadmin','2026-06-29 22:21:19');
/*!40000 ALTER TABLE `audit_logs` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `candidates`
--

DROP TABLE IF EXISTS `candidates`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `candidates` (
  `candidate_id` int(11) NOT NULL AUTO_INCREMENT,
  `election_id` int(11) NOT NULL,
  `full_name` varchar(100) NOT NULL,
  `position` varchar(50) NOT NULL,
  `partylist` varchar(100) DEFAULT NULL,
  PRIMARY KEY (`candidate_id`),
  KEY `election_id` (`election_id`),
  CONSTRAINT `candidates_ibfk_1` FOREIGN KEY (`election_id`) REFERENCES `elections` (`election_id`)
) ENGINE=InnoDB AUTO_INCREMENT=19 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `candidates`
--

LOCK TABLES `candidates` WRITE;
/*!40000 ALTER TABLE `candidates` DISABLE KEYS */;
INSERT INTO `candidates` VALUES (1,1,'Noel Londres','President','Progress Party List'),(2,1,'Joshua Enriquez','President','Palubog Party List'),(3,1,'Floyd Mendoza','Vice President','Palubog Party LIst'),(4,1,'Jillan Egonio','Vice President','Progress Party LIst'),(5,1,'Angelica Rubin','Secretary','Progress Party LIst'),(6,1,'Christel Salipuran','Secretary','Palubog Party LIst'),(7,1,'Joshua Duroga','Auditor','Progress Party LIst'),(8,1,'JR Dela Rosa','Auditor','Palubog Party LIst'),(9,1,'Romulo Genoguin','Public Information Officer (PIO)','Progress Party LIst'),(10,1,'Glyfa Paglinawan','Public Information Officer (PIO)','Palubog Party LIst'),(11,1,'Jozil Avila','Peace Officer','Progress Party LIst'),(12,1,'Ezra Silvestrece','Peace Officer','Palubog Party LIst'),(13,1,'Grush Avila','Campus Representative','Progress Party LIst'),(14,1,'Joebert Canezares','Campus Representative','Palubog Party LIst'),(15,1,'Jam Wuzniak','Muse','Progress Party LIst'),(16,1,'Dabura Horseback','Muse','Palubog Party LIst'),(17,1,'Rhenz Paul Padoc','Escort','Progress Party LIst'),(18,1,'Dexter Alvarez','Escort','Palubog Party LIst');
/*!40000 ALTER TABLE `candidates` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `courses`
--

DROP TABLE IF EXISTS `courses`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `courses` (
  `course_id` int(11) NOT NULL AUTO_INCREMENT,
  `course_name` varchar(100) NOT NULL,
  PRIMARY KEY (`course_id`),
  UNIQUE KEY `course_name` (`course_name`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `courses`
--

LOCK TABLES `courses` WRITE;
/*!40000 ALTER TABLE `courses` DISABLE KEYS */;
INSERT INTO `courses` VALUES (3,'DIP-CRIM'),(4,'DIP-ENTREP'),(1,'DIP-IT'),(2,'DIP-TOURISM');
/*!40000 ALTER TABLE `courses` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `elections`
--

DROP TABLE IF EXISTS `elections`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `elections` (
  `election_id` int(11) NOT NULL AUTO_INCREMENT,
  `election_name` varchar(100) NOT NULL,
  `election_status` varchar(20) NOT NULL DEFAULT 'Closed',
  `created_at` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`election_id`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `elections`
--

LOCK TABLES `elections` WRITE;
/*!40000 ALTER TABLE `elections` DISABLE KEYS */;
INSERT INTO `elections` VALUES (1,'2026 Student Council Election','Open','2026-05-02 22:30:52'),(2,'2027 Student Council Election','Closed','2026-05-03 20:45:58');
/*!40000 ALTER TABLE `elections` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `email_verification_requests`
--

DROP TABLE IF EXISTS `email_verification_requests`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `email_verification_requests` (
  `request_id` int(11) NOT NULL AUTO_INCREMENT,
  `student_id` varchar(50) NOT NULL,
  `email` varchar(150) NOT NULL,
  `purpose` varchar(30) NOT NULL,
  `code_hash` varchar(255) DEFAULT NULL,
  `status` varchar(20) NOT NULL DEFAULT 'PENDING',
  `expires_at` datetime DEFAULT NULL,
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `sent_at` datetime DEFAULT NULL,
  `used_at` datetime DEFAULT NULL,
  `error_message` text DEFAULT NULL,
  PRIMARY KEY (`request_id`),
  KEY `idx_email_requests_status` (`status`,`purpose`,`created_at`),
  KEY `idx_email_requests_student` (`student_id`,`email`,`purpose`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `email_verification_requests`
--

LOCK TABLES `email_verification_requests` WRITE;
/*!40000 ALTER TABLE `email_verification_requests` DISABLE KEYS */;
INSERT INTO `email_verification_requests` VALUES (1,'100','bagunasnoel@gmail.com','REGISTRATION','52c22fa047b4fc3c03beafc9e9b9c1b86ceb91d5dc2b5c807a801b604c65e4ce','USED','2026-06-27 20:38:49','2026-06-27 20:28:40','2026-06-27 20:28:49','2026-06-27 20:29:56',NULL),(2,'100','bagunasnoel@gmail.com','PASSWORD_RESET','c879f9d4524f871c26e93fb99f0e5be22899d4632cf3befdff0babbc08444e27','SENT','2026-06-27 21:11:58','2026-06-27 21:01:48','2026-06-27 21:01:58',NULL,NULL);
/*!40000 ALTER TABLE `email_verification_requests` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `party_lists`
--

DROP TABLE IF EXISTS `party_lists`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `party_lists` (
  `partylist_id` int(11) NOT NULL AUTO_INCREMENT,
  `partylist_name` varchar(100) NOT NULL,
  `election_id` int(11) NOT NULL,
  PRIMARY KEY (`partylist_id`),
  UNIQUE KEY `partylist_name` (`partylist_name`),
  KEY `fk_party_lists_election` (`election_id`),
  CONSTRAINT `fk_party_lists_election` FOREIGN KEY (`election_id`) REFERENCES `elections` (`election_id`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `party_lists`
--

LOCK TABLES `party_lists` WRITE;
/*!40000 ALTER TABLE `party_lists` DISABLE KEYS */;
INSERT INTO `party_lists` VALUES (1,'Palubog Party LIst',1),(2,'Progress Party LIst',1),(3,'Palubogs Party LIst',2);
/*!40000 ALTER TABLE `party_lists` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `positions`
--

DROP TABLE IF EXISTS `positions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `positions` (
  `position_id` int(11) NOT NULL AUTO_INCREMENT,
  `position_name` varchar(100) NOT NULL,
  `election_id` int(11) DEFAULT NULL,
  PRIMARY KEY (`position_id`),
  UNIQUE KEY `position_name` (`position_name`),
  KEY `fk_positions_election` (`election_id`),
  CONSTRAINT `fk_positions_election` FOREIGN KEY (`election_id`) REFERENCES `elections` (`election_id`)
) ENGINE=InnoDB AUTO_INCREMENT=11 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `positions`
--

LOCK TABLES `positions` WRITE;
/*!40000 ALTER TABLE `positions` DISABLE KEYS */;
INSERT INTO `positions` VALUES (1,'President',NULL),(2,'Vice President',NULL),(3,'Secretary',NULL),(5,'Auditor',NULL),(6,'Public Information Officer (PIO)',NULL),(7,'Peace Officer',NULL),(8,'Campus Representative',NULL),(9,'Muse',NULL),(10,'Escort',NULL);
/*!40000 ALTER TABLE `positions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `role_permissions`
--

DROP TABLE IF EXISTS `role_permissions`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `role_permissions` (
  `permission_id` int(11) NOT NULL AUTO_INCREMENT,
  `role_name` varchar(30) NOT NULL,
  `feature_key` varchar(80) NOT NULL,
  `can_access` tinyint(1) NOT NULL DEFAULT 0,
  `created_at` datetime NOT NULL DEFAULT current_timestamp(),
  `updated_at` datetime DEFAULT NULL,
  PRIMARY KEY (`permission_id`),
  UNIQUE KEY `uq_role_feature` (`role_name`,`feature_key`)
) ENGINE=InnoDB AUTO_INCREMENT=147 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `role_permissions`
--

LOCK TABLES `role_permissions` WRITE;
/*!40000 ALTER TABLE `role_permissions` DISABLE KEYS */;
INSERT INTO `role_permissions` VALUES (1,'SuperAdmin','MANAGE_ADMINS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(2,'SuperAdmin','MANAGE_STUDENTS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(3,'SuperAdmin','MANAGE_ELECTIONS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(4,'SuperAdmin','MANAGE_CANDIDATES',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(5,'SuperAdmin','CHECK_VOTING_STATUS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(6,'SuperAdmin','VIEW_RESULTS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(7,'SuperAdmin','AUDIT_LOGS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(8,'SuperAdmin','IP_SETTINGS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(9,'SuperAdmin','DATABASE_BACKUP',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(10,'SuperAdmin','EMAIL_SENDER',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(11,'SuperAdmin','ROLE_ACCESS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(12,'Admin','MANAGE_ADMINS',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(13,'Admin','MANAGE_STUDENTS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(14,'Admin','MANAGE_ELECTIONS',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(15,'Admin','MANAGE_CANDIDATES',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(16,'Admin','CHECK_VOTING_STATUS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(17,'Admin','VIEW_RESULTS',1,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(18,'Admin','AUDIT_LOGS',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(19,'Admin','IP_SETTINGS',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(20,'Admin','DATABASE_BACKUP',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(21,'Admin','EMAIL_SENDER',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(22,'Admin','ROLE_ACCESS',0,'2026-06-27 22:03:41','2026-06-27 22:53:14'),(34,'SuperAdmin','STUDENT_REGISTER',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(35,'SuperAdmin','STUDENT_PASSWORD_RESET',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(36,'SuperAdmin','STUDENT_VOTING',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(37,'SuperAdmin','STUDENT_CHECK_STATUS',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(38,'Admin','STUDENT_REGISTER',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(39,'Admin','STUDENT_PASSWORD_RESET',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(40,'Admin','STUDENT_VOTING',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(41,'Admin','STUDENT_CHECK_STATUS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(42,'Student','MANAGE_ADMINS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(43,'Student','MANAGE_STUDENTS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(44,'Student','MANAGE_ELECTIONS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(45,'Student','MANAGE_CANDIDATES',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(46,'Student','CHECK_VOTING_STATUS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(47,'Student','VIEW_RESULTS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(48,'Student','AUDIT_LOGS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(49,'Student','IP_SETTINGS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(50,'Student','DATABASE_BACKUP',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(51,'Student','EMAIL_SENDER',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(52,'Student','ROLE_ACCESS',0,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(53,'Student','STUDENT_REGISTER',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(54,'Student','STUDENT_PASSWORD_RESET',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(55,'Student','STUDENT_VOTING',1,'2026-06-27 22:28:44','2026-06-27 22:53:14'),(56,'Student','STUDENT_CHECK_STATUS',1,'2026-06-27 22:28:44','2026-06-27 22:53:14');
/*!40000 ALTER TABLE `role_permissions` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `sections`
--

DROP TABLE IF EXISTS `sections`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `sections` (
  `section_id` int(11) NOT NULL AUTO_INCREMENT,
  `section_name` varchar(100) NOT NULL,
  PRIMARY KEY (`section_id`),
  UNIQUE KEY `section_name` (`section_name`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `sections`
--

LOCK TABLES `sections` WRITE;
/*!40000 ALTER TABLE `sections` DISABLE KEYS */;
INSERT INTO `sections` VALUES (1,'BLOCK 1'),(2,'BLOCK 2'),(3,'BLOCK 3'),(4,'BLOCK 4'),(5,'BLOCK 5');
/*!40000 ALTER TABLE `sections` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `student_email_verification_codes`
--

DROP TABLE IF EXISTS `student_email_verification_codes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `student_email_verification_codes` (
  `code_id` int(11) NOT NULL AUTO_INCREMENT,
  `student_id` int(11) NOT NULL,
  `email` varchar(100) NOT NULL,
  `purpose` varchar(30) NOT NULL,
  `code_hash` varchar(255) NOT NULL,
  `expires_at` datetime NOT NULL,
  `is_used` tinyint(1) NOT NULL DEFAULT 0,
  `created_at` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`code_id`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `student_email_verification_codes`
--

LOCK TABLES `student_email_verification_codes` WRITE;
/*!40000 ALTER TABLE `student_email_verification_codes` DISABLE KEYS */;
/*!40000 ALTER TABLE `student_email_verification_codes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `students`
--

DROP TABLE IF EXISTS `students`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `students` (
  `student_id` int(11) NOT NULL AUTO_INCREMENT,
  `full_name` varchar(100) NOT NULL,
  `last_name` varchar(50) NOT NULL,
  `course` varchar(100) NOT NULL,
  `year_level` varchar(50) DEFAULT NULL,
  `section` varchar(50) DEFAULT NULL,
  `email` varchar(100) DEFAULT NULL,
  `password_hash` varchar(255) DEFAULT NULL,
  `is_registered` tinyint(1) DEFAULT 0,
  `is_active` tinyint(1) DEFAULT 1,
  `failed_login_attempts` int(11) NOT NULL DEFAULT 0,
  `lockout_until` datetime DEFAULT NULL,
  `last_login_at` datetime DEFAULT NULL,
  PRIMARY KEY (`student_id`)
) ENGINE=InnoDB AUTO_INCREMENT=123458 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `students`
--

LOCK TABLES `students` WRITE;
/*!40000 ALTER TABLE `students` DISABLE KEYS */;
INSERT INTO `students` VALUES (100,'Noel','Londres','DIP-IT','3','BLOCK 1','bagunasnoel@gmail.com','PBKDF2-SHA256$100000$aG1riLrgL6lHnJHgfzZBjA==$Bp9ieTk0qHU34acpM3dmS1S8s4wH9AOUo9huktIMSzc=',1,1,0,NULL,'2026-06-27 23:24:28');
/*!40000 ALTER TABLE `students` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `users` (
  `user_id` int(11) NOT NULL AUTO_INCREMENT,
  `username` varchar(50) NOT NULL,
  `password_hash` varchar(255) NOT NULL,
  `role` varchar(20) NOT NULL,
  `is_active` tinyint(1) DEFAULT 1,
  `full_name` varchar(100) NOT NULL DEFAULT 'No Name',
  `failed_login_attempts` int(11) NOT NULL DEFAULT 0,
  `lockout_until` datetime DEFAULT NULL,
  `last_login_at` datetime DEFAULT NULL,
  PRIMARY KEY (`user_id`),
  UNIQUE KEY `username` (`username`)
) ENGINE=InnoDB AUTO_INCREMENT=6 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'superadmin','PBKDF2-SHA256$100000$oQ+6R5xohD1nonUzxL734w==$qMwT3RDAaIEfnWffyNJS6eTwCu3sWNxGOaAzvq9RIBI=','SuperAdmin',1,'Main Super Admin',0,NULL,'2026-06-29 22:21:19'),(5,'Admin1','PBKDF2-SHA256$100000$3ie6wc0prF4jzVkXL5tmPw==$zyvruwkz+W+H9U7vyRtFg3doVsugkhP/OVc6HhJ5p+c=','Admin',1,'Adviser',0,NULL,'2026-06-27 22:53:31');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `voter_ledger`
--

DROP TABLE IF EXISTS `voter_ledger`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `voter_ledger` (
  `ledger_id` int(11) NOT NULL AUTO_INCREMENT,
  `student_id` int(11) NOT NULL,
  `election_id` int(11) NOT NULL,
  `has_voted` tinyint(1) DEFAULT 0,
  `voted_at` datetime DEFAULT NULL,
  PRIMARY KEY (`ledger_id`),
  UNIQUE KEY `student_id` (`student_id`,`election_id`),
  KEY `election_id` (`election_id`),
  CONSTRAINT `voter_ledger_ibfk_1` FOREIGN KEY (`student_id`) REFERENCES `students` (`student_id`),
  CONSTRAINT `voter_ledger_ibfk_2` FOREIGN KEY (`election_id`) REFERENCES `elections` (`election_id`)
) ENGINE=InnoDB AUTO_INCREMENT=8 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `voter_ledger`
--

LOCK TABLES `voter_ledger` WRITE;
/*!40000 ALTER TABLE `voter_ledger` DISABLE KEYS */;
/*!40000 ALTER TABLE `voter_ledger` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `votes`
--

DROP TABLE IF EXISTS `votes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `votes` (
  `vote_id` int(11) NOT NULL AUTO_INCREMENT,
  `student_id` varchar(50) DEFAULT NULL,
  `election_id` int(11) NOT NULL,
  `candidate_id` int(11) NOT NULL,
  `vote_hash` varchar(255) NOT NULL,
  `submitted_at` datetime DEFAULT current_timestamp(),
  PRIMARY KEY (`vote_id`),
  KEY `election_id` (`election_id`),
  KEY `candidate_id` (`candidate_id`),
  CONSTRAINT `votes_ibfk_1` FOREIGN KEY (`election_id`) REFERENCES `elections` (`election_id`),
  CONSTRAINT `votes_ibfk_2` FOREIGN KEY (`candidate_id`) REFERENCES `candidates` (`candidate_id`)
) ENGINE=InnoDB AUTO_INCREMENT=22 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `votes`
--

LOCK TABLES `votes` WRITE;
/*!40000 ALTER TABLE `votes` DISABLE KEYS */;
/*!40000 ALTER TABLE `votes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `year_levels`
--

DROP TABLE IF EXISTS `year_levels`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `year_levels` (
  `year_level_id` int(11) NOT NULL AUTO_INCREMENT,
  `year_level_name` varchar(50) NOT NULL,
  PRIMARY KEY (`year_level_id`),
  UNIQUE KEY `year_level_name` (`year_level_name`)
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `year_levels`
--

LOCK TABLES `year_levels` WRITE;
/*!40000 ALTER TABLE `year_levels` DISABLE KEYS */;
INSERT INTO `year_levels` VALUES (1,'1'),(2,'2'),(3,'3'),(4,'4');
/*!40000 ALTER TABLE `year_levels` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Dumping events for database 'secure_campus_voting'
--

--
-- Dumping routines for database 'secure_campus_voting'
--
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-06-29 22:21:54
