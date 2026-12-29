-- MySQL dump 10.13  Distrib 9.7.1, for Win64 (x86_64)
--
-- Host: localhost    Database: sushi_db
-- ------------------------------------------------------
-- Server version	9.7.1

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!50503 SET NAMES utf8mb4 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;
SET @MYSQLDUMP_TEMP_LOG_BIN = @@SESSION.SQL_LOG_BIN;
SET @@SESSION.SQL_LOG_BIN= 0;

--
-- GTID state at the beginning of the backup 
--

SET @@GLOBAL.GTID_PURGED=/*!80000 '+'*/ '491e637e-85d1-11f1-bfb5-0250a675194f:1-64';

--
-- Table structure for table `products`
--

DROP TABLE IF EXISTS `products`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `products` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Description` text COLLATE utf8mb4_unicode_ci,
  `Price` decimal(10,2) NOT NULL,
  `ImageUrl` varchar(255) COLLATE utf8mb4_unicode_ci DEFAULT NULL,
  `Category` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Stock` int DEFAULT NULL,
  PRIMARY KEY (`Id`)
) ENGINE=InnoDB AUTO_INCREMENT=21 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `products`
--

LOCK TABLES `products` WRITE;
/*!40000 ALTER TABLE `products` DISABLE KEYS */;
INSERT INTO `products` VALUES (1,'Стейк Рибай','Мраморная говядина, соус демиглас',1200.00,'/images/steak.jpg','popular',8),(2,'Паста Карбонара','Спагетти, бекон, пармезан',650.00,'/images/carbonara.jpg','popular',8),(3,'Цезарь с курицей','Салат, курица, сухарики',480.00,'/images/caesar.jpg','popular',8),(4,'Том Ям','Креветки, кокосовое молоко',720.00,'/images/tomyam.jpg','popular',8),(5,'Тирамису','Маскарпоне, кофе, какао',390.00,'/images/tiramisu.jpg','popular',8),(6,'Стейк Рибай','Мраморная говядина',1200.00,'/images/steak.jpg','hot',6),(7,'Стейк Нью-Йорк','Говядина, перец',1100.00,'/images/ny-steak.jpg','hot',6),(8,'Куриное филе','Курица, овощи гриль',580.00,'/images/chicken.jpg','hot',6),(9,'Лосось на гриле','Лосось, лимон, травы',890.00,'/images/salmon.jpg','hot',6),(10,'Бургер','Говядина, сыр, бекон',650.00,'/images/burger.jpg','hot',6),(11,'Ребра BBQ','Свиные ребра, соус',950.00,'/images/ribs.jpg','hot',6),(12,'Ролл Калифорния','Краб, авокадо',420.00,'/images/california.jpg','sushi',10),(13,'Ролл Филадельфия','Лосось, сыр',450.00,'/images/philadelphia.jpg','sushi',10),(14,'Суши с тунцом','Тунец, рис',290.00,'/images/maguro.jpg','sushi',10),(15,'Суши с лососем','Лосось, рис',260.00,'/images/sake.jpg','sushi',10),(16,'Гункан','Рис, икра, нори',180.00,'/images/gunkan.jpg','sushi',10),(17,'Лимонад','Домашний, 0.5л',180.00,'/images/lemonade.jpg','drinks',15),(18,'Мохито','Безалкогольный',250.00,'/images/mojito.jpg','drinks',15),(19,'Кофе','Американо',150.00,'/images/coffee.jpg','drinks',15),(20,'Чай','Зелёный/чёрный',120.00,'/images/tea.jpg','drinks',15);
/*!40000 ALTER TABLE `products` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `users`
--

DROP TABLE IF EXISTS `users`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!50503 SET character_set_client = utf8mb4 */;
CREATE TABLE `users` (
  `Id` int NOT NULL AUTO_INCREMENT,
  `Name` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Email` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `Phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  PRIMARY KEY (`Id`),
  UNIQUE KEY `Email` (`Email`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `users`
--

LOCK TABLES `users` WRITE;
/*!40000 ALTER TABLE `users` DISABLE KEYS */;
INSERT INTO `users` VALUES (1,'Дмитрий','MyReal@electroni.pochta','8 800 555 35 35');
/*!40000 ALTER TABLE `users` ENABLE KEYS */;
UNLOCK TABLES;
SET @@SESSION.SQL_LOG_BIN = @MYSQLDUMP_TEMP_LOG_BIN;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-08-10 12:57:21
