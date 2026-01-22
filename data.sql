-- MySQL dump 10.13  Distrib 5.7.17, for Win64 (x86_64)
--
-- Host: 127.0.0.1    Database: mydb
-- ------------------------------------------------------
-- Server version	5.5.5-10.4.32-MariaDB

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `tcancelorder`
--

DROP TABLE IF EXISTS `tcancelorder`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tcancelorder` (
  `IdCancelOrder` varchar(2) NOT NULL,
  `IDRequestOrder` varchar(2) NOT NULL,
  `AlasanCancel` varchar(45) DEFAULT NULL,
  `WaktuCancel` datetime DEFAULT NULL,
  PRIMARY KEY (`IdCancelOrder`),
  KEY `fk_tCancelOrder_tRequestOrder1_idx` (`IDRequestOrder`),
  CONSTRAINT `fk_tCancelOrder_tRequestOrder1` FOREIGN KEY (`IDRequestOrder`) REFERENCES `trequestorder` (`IDRequestOrder`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tcancelorder`
--

LOCK TABLES `tcancelorder` WRITE;
/*!40000 ALTER TABLE `tcancelorder` DISABLE KEYS */;
INSERT INTO `tcancelorder` VALUES ('01','12','Driver terlalu lama','2026-01-17 02:16:12'),('02','12','Driver terlalu lama','2026-01-17 02:16:14'),('03','12','Driver terlalu lama','2026-01-17 02:22:13'),('04','12','Driver terlalu lama','2026-01-17 02:23:04'),('05','11','Harga mahal','2026-01-17 02:25:40'),('06','15','Ganti rencana','2026-01-19 17:42:07'),('07','16','Ganti rencana','2026-01-20 06:27:33'),('08','24','Ganti rencana','2026-01-20 21:28:12'),('09','28','Harga mahal','2026-01-21 08:06:11');
/*!40000 ALTER TABLE `tcancelorder` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tdetailnotagaskan`
--

DROP TABLE IF EXISTS `tdetailnotagaskan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tdetailnotagaskan` (
  `IDDetailNotaGasKan` varchar(45) NOT NULL,
  `KodeMenu` varchar(2) NOT NULL,
  `NomorNota` varchar(8) NOT NULL,
  `Jumlah` int(11) DEFAULT NULL,
  `HargaSatuan` double DEFAULT NULL,
  `SubTotal` double DEFAULT NULL,
  PRIMARY KEY (`KodeMenu`,`NomorNota`,`IDDetailNotaGasKan`),
  KEY `fk_tMenu_has_tNotaGasLivery_tNotaGasLivery1_idx` (`NomorNota`),
  KEY `fk_tMenu_has_tNotaGasLivery_tMenu1_idx` (`KodeMenu`),
  CONSTRAINT `fk_tMenu_has_tNotaGasLivery_tMenu1` FOREIGN KEY (`KodeMenu`) REFERENCES `tmenu` (`KodeMenu`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tMenu_has_tNotaGasLivery_tNotaGasLivery1` FOREIGN KEY (`NomorNota`) REFERENCES `tnotagaslivery` (`NomorNota`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tdetailnotagaskan`
--

LOCK TABLES `tdetailnotagaskan` WRITE;
/*!40000 ALTER TABLE `tdetailnotagaskan` DISABLE KEYS */;
/*!40000 ALTER TABLE `tdetailnotagaskan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tdetailnotagasride`
--

DROP TABLE IF EXISTS `tdetailnotagasride`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tdetailnotagasride` (
  `IDRequestOrder` varchar(2) NOT NULL,
  `NomorNota` varchar(8) NOT NULL,
  `JenisBiaya` enum('Biaya Jarak','Driver Wanita','Motor Baru','Wanita & Motor Baru') DEFAULT NULL,
  `Keterangan` varchar(100) DEFAULT NULL,
  `Jumlah` double unsigned zerofill DEFAULT NULL,
  PRIMARY KEY (`IDRequestOrder`,`NomorNota`),
  KEY `fk_tRequestOrder_has_tNotaGasLivery_tNotaGasLivery1_idx` (`NomorNota`),
  KEY `fk_tRequestOrder_has_tNotaGasLivery_tRequestOrder1_idx` (`IDRequestOrder`),
  CONSTRAINT `fk_tRequestOrder_has_tNotaGasLivery_tNotaGasLivery1` FOREIGN KEY (`NomorNota`) REFERENCES `tnotagaslivery` (`NomorNota`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tRequestOrder_has_tNotaGasLivery_tRequestOrder1` FOREIGN KEY (`IDRequestOrder`) REFERENCES `trequestorder` (`IDRequestOrder`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tdetailnotagasride`
--

LOCK TABLES `tdetailnotagasride` WRITE;
/*!40000 ALTER TABLE `tdetailnotagasride` DISABLE KEYS */;
/*!40000 ALTER TABLE `tdetailnotagasride` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tdriver`
--

DROP TABLE IF EXISTS `tdriver`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tdriver` (
  `KodeDriver` varchar(3) NOT NULL,
  `IdUser` varchar(2) NOT NULL,
  `StatusDriver` tinyint(4) DEFAULT NULL,
  `RatingDriver` double DEFAULT NULL,
  `SaldoDriver` double DEFAULT NULL,
  PRIMARY KEY (`KodeDriver`),
  KEY `fk_tDriver_tUser1_idx` (`IdUser`),
  CONSTRAINT `fk_tDriver_tUser1` FOREIGN KEY (`IdUser`) REFERENCES `tuser` (`IdUser`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tdriver`
--

LOCK TABLES `tdriver` WRITE;
/*!40000 ALTER TABLE `tdriver` DISABLE KEYS */;
INSERT INTO `tdriver` VALUES ('01','02',0,3,NULL),('02','17',0,4,NULL),('03','18',0,5,NULL),('D0','25',0,0,0),('D01','28',0,0,0),('D02','29',0,0,0),('D03','29',0,0,0),('D04','30',0,0,0),('D05','31',0,0,0),('D06','32',0,0,0),('D07','33',0,0,0),('D08','34',0,0,0),('D09','35',0,0,0),('D10','36',0,0,0),('D11','37',0,0,0),('D12','38',0,0,0),('D13','39',0,0,0),('D14','40',0,0,0),('D15','41',0,0,0);
/*!40000 ALTER TABLE `tdriver` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `thistorypenarikan`
--

DROP TABLE IF EXISTS `thistorypenarikan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `thistorypenarikan` (
  `IDPenarikan` varchar(2) NOT NULL,
  `TanggalPenarikan` datetime DEFAULT NULL,
  `JumlahPenarikan` double DEFAULT NULL,
  `KodeDriver` varchar(3) NOT NULL,
  PRIMARY KEY (`IDPenarikan`),
  KEY `fk_tHistoryPenarikan_tDriver1_idx` (`KodeDriver`),
  CONSTRAINT `fk_tHistoryPenarikan_tDriver1` FOREIGN KEY (`KodeDriver`) REFERENCES `tdriver` (`KodeDriver`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `thistorypenarikan`
--

LOCK TABLES `thistorypenarikan` WRITE;
/*!40000 ALTER TABLE `thistorypenarikan` DISABLE KEYS */;
/*!40000 ALTER TABLE `thistorypenarikan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `thistorytopup`
--

DROP TABLE IF EXISTS `thistorytopup`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `thistorytopup` (
  `IDTopUp` varchar(2) NOT NULL,
  `IDUser` varchar(2) NOT NULL,
  `UangMasuk` double DEFAULT NULL,
  `UangKeluar` double DEFAULT NULL,
  `WaktuTopUp` datetime DEFAULT NULL,
  `MetodeBayar` enum('BCA','Transfer','QRIS') DEFAULT NULL,
  PRIMARY KEY (`IDTopUp`),
  KEY `fk_tWallet_tUser1_idx` (`IDUser`),
  CONSTRAINT `fk_tWallet_tUser1` FOREIGN KEY (`IDUser`) REFERENCES `tuser` (`IdUser`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `thistorytopup`
--

LOCK TABLES `thistorytopup` WRITE;
/*!40000 ALTER TABLE `thistorytopup` DISABLE KEYS */;
INSERT INTO `thistorytopup` VALUES ('01','01',20000,NULL,'2026-01-18 00:24:26','BCA'),('02','01',1000000,NULL,'2026-01-18 00:25:10','Transfer'),('03','01',1000000,NULL,'2026-01-19 17:31:45','Transfer'),('04','20',1000000,NULL,'2026-01-20 20:27:51','QRIS'),('05','19',100000,NULL,'2026-01-20 20:34:34','Transfer'),('06','01',50000,NULL,'2026-01-20 21:28:36','Transfer'),('07','21',1000000,NULL,'2026-01-21 08:00:21','Transfer');
/*!40000 ALTER TABLE `thistorytopup` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tkendaraan`
--

DROP TABLE IF EXISTS `tkendaraan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tkendaraan` (
  `IdKendaraan` varchar(2) NOT NULL,
  `MerkKendaraan` varchar(45) DEFAULT NULL,
  `TahunProduksi` date DEFAULT NULL,
  `StatusKendaraan` enum('Aktif','Tidak Aktif') DEFAULT NULL,
  `KodeDriver` varchar(3) NOT NULL,
  `PlatNomor` varchar(45) NOT NULL,
  PRIMARY KEY (`IdKendaraan`),
  UNIQUE KEY `PlatNomor_UNIQUE` (`PlatNomor`),
  KEY `fk_tKendaraan_tDriver1_idx` (`KodeDriver`),
  CONSTRAINT `fk_tKendaraan_tDriver1` FOREIGN KEY (`KodeDriver`) REFERENCES `tdriver` (`KodeDriver`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tkendaraan`
--

LOCK TABLES `tkendaraan` WRITE;
/*!40000 ALTER TABLE `tkendaraan` DISABLE KEYS */;
INSERT INTO `tkendaraan` VALUES ('01','VARIO 155','2023-01-11','Aktif','01','L 3371 ABT'),('02','VARIO 160','2022-01-11','Aktif','02','W 3371 ABT'),('03','MIO RACING','2021-01-11','Aktif','03','S 3371 ABT'),('04','awa','0000-00-00','Aktif','D03','awa'),('05','awaw','2026-01-22','Aktif','D14','awaw');
/*!40000 ALTER TABLE `tkendaraan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tlokasi`
--

DROP TABLE IF EXISTS `tlokasi`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tlokasi` (
  `idLokasi` varchar(2) NOT NULL,
  `NamaLokasi` varchar(100) DEFAULT NULL,
  `Latitude` decimal(9,6) DEFAULT NULL,
  `Longitude` decimal(9,6) DEFAULT NULL,
  PRIMARY KEY (`idLokasi`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tlokasi`
--

LOCK TABLES `tlokasi` WRITE;
/*!40000 ALTER TABLE `tlokasi` DISABLE KEYS */;
INSERT INTO `tlokasi` VALUES ('01','Kampus UBAYA Tenggilis',-7.319563,112.768845),('02','Galaxy Mall Surabaya',-7.274742,112.781915),('03','Terminal Bungurasih',-7.351895,112.715538),('04','Royal Plaza Surabaya',-7.308098,112.736909),('05','Stasiun Gubeng',-7.265306,112.752125),('06','Tunjungan Plaza',-7.262441,112.738038),('07','Bandara Juanda',-7.379915,112.786019),('08','Alun-Alun Sidoarjo',-7.446401,112.718070),('09','ITS Surabaya',-7.281865,112.794310),('10','Pakuwon Mall',-7.288611,112.675292),('11','Ciputra World Surabaya',-7.292889,112.729889),('12','Surabaya Zoo',-7.295570,112.736921),('13','Pusat Kuliner Gubeng',-7.000000,112.744723),('14','Area Mall Galaxy',-7.275000,112.775432),('15','Sentra Manyar',-7.282341,112.766543);
/*!40000 ALTER TABLE `tlokasi` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tmenu`
--

DROP TABLE IF EXISTS `tmenu`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tmenu` (
  `KodeMenu` varchar(2) NOT NULL,
  `NamaMenu` varchar(45) DEFAULT NULL,
  `HargaMenu` int(11) DEFAULT NULL,
  `DeskripsiMenu` varchar(45) DEFAULT NULL,
  `StatusMenu` enum('Halal','NonHalal') DEFAULT NULL,
  `KategoriMenu` varchar(45) DEFAULT NULL,
  `StokMenu` int(11) DEFAULT NULL,
  `KodeTenan` varchar(4) NOT NULL,
  PRIMARY KEY (`KodeMenu`),
  KEY `fk_tMenu_tTenan1_idx` (`KodeTenan`),
  CONSTRAINT `fk_tMenu_tTenan1` FOREIGN KEY (`KodeTenan`) REFERENCES `ttenan` (`KodeTenan`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tmenu`
--

LOCK TABLES `tmenu` WRITE;
/*!40000 ALTER TABLE `tmenu` DISABLE KEYS */;
INSERT INTO `tmenu` VALUES ('01','Nasi Rendang',25000,'Rendang daging sapi bumbu rempah','Halal','Makanan',20,'01'),('02','Es Teh Manis',5000,'Teh melati dingin segar','Halal','Minuman',50,'01'),('03','Kopi Susu Gula Aren',18000,'Kopi susu dengan gula aren asli','Halal','Minuman',30,'02'),('04','Bakso Super Urat',20000,'Bakso urat besar dengan kuah kaldu','NonHalal','Makanan',25,'03'),('05','Salmon Mentai Roll',45000,'Sushi roll dengan topping salmon','Halal','Makanan',15,'04'),('06','Ayam Bakar Madu',28000,'Ayam bakar dengan bumbu madu','Halal','Makanan',12,'05');
/*!40000 ALTER TABLE `tmenu` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tnotagaslivery`
--

DROP TABLE IF EXISTS `tnotagaslivery`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tnotagaslivery` (
  `NomorNota` varchar(8) NOT NULL,
  `WaktuTransaksiAkhir` datetime NOT NULL,
  `Rating` double DEFAULT NULL,
  `IDRequestOrder` varchar(2) NOT NULL,
  PRIMARY KEY (`NomorNota`),
  KEY `fk_tNotaGasLivery_tRequestOrder1_idx` (`IDRequestOrder`),
  CONSTRAINT `fk_tNotaGasLivery_tRequestOrder1` FOREIGN KEY (`IDRequestOrder`) REFERENCES `trequestorder` (`IDRequestOrder`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tnotagaslivery`
--

LOCK TABLES `tnotagaslivery` WRITE;
/*!40000 ALTER TABLE `tnotagaslivery` DISABLE KEYS */;
INSERT INTO `tnotagaslivery` VALUES ('NT001','2026-01-17 16:55:41',4,'01'),('NT002','2026-01-19 17:42:29',4,'03'),('NT003','2026-01-19 17:42:43',3,'06'),('NT004','2026-01-19 17:42:55',5,'13'),('NT005','2026-01-20 21:33:31',3,'17'),('NT006','2026-01-21 00:42:18',5,'26'),('NT007','2026-01-21 00:45:15',2,'27'),('NT008','2026-01-21 08:30:49',5,'29'),('NT009','2026-01-21 08:40:52',4,'30'),('NT010','2026-01-21 08:48:08',5,'31'),('NT011','2026-01-22 10:14:15',3,'32'),('NT012','2026-01-22 10:18:14',2,'33');
/*!40000 ALTER TABLE `tnotagaslivery` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `treportorder`
--

DROP TABLE IF EXISTS `treportorder`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `treportorder` (
  `IdReportOrder` varchar(2) NOT NULL,
  `IDRequestOrder` varchar(2) NOT NULL,
  `AlasanReport` varchar(45) DEFAULT NULL,
  `WaktuReport` datetime DEFAULT NULL,
  PRIMARY KEY (`IdReportOrder`),
  KEY `fk_tReportOrder_tRequestOrder1_idx` (`IDRequestOrder`),
  CONSTRAINT `fk_tReportOrder_tRequestOrder1` FOREIGN KEY (`IDRequestOrder`) REFERENCES `trequestorder` (`IDRequestOrder`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `treportorder`
--

LOCK TABLES `treportorder` WRITE;
/*!40000 ALTER TABLE `treportorder` DISABLE KEYS */;
INSERT INTO `treportorder` VALUES ('01','12','aw','2026-01-17 02:22:02'),('02','10','Han Elek','2026-01-17 02:28:14'),('03','15','HanKocak','2026-01-19 17:41:55'),('04','28','gntg','2026-01-21 08:05:54');
/*!40000 ALTER TABLE `treportorder` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `trequestorder`
--

DROP TABLE IF EXISTS `trequestorder`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `trequestorder` (
  `IDRequestOrder` varchar(2) NOT NULL,
  `IdUser` varchar(2) NOT NULL,
  `JenisLayanan` enum('GasRide','GasKan','GasSend') DEFAULT NULL,
  `LokasiAwal` varchar(100) NOT NULL,
  `LokasiAkhir` varchar(100) NOT NULL,
  `WaktuRequest` datetime DEFAULT NULL,
  `StatusRequest` enum('Menunggu','Diterima','Cancel','Selesai') DEFAULT NULL,
  `JarakKM` double DEFAULT NULL,
  `TotalHarga` double DEFAULT NULL,
  `IdKendaraan` varchar(2) DEFAULT NULL,
  `MetodePembayaran` enum('GasMon','Poin') DEFAULT NULL,
  `DriverWanita` tinyint(4) DEFAULT NULL,
  `MotorBaru` tinyint(4) DEFAULT NULL,
  `KodeTenan` varchar(4) NOT NULL,
  PRIMARY KEY (`IDRequestOrder`),
  KEY `fk_tRequestOrder_tLokasi1_idx` (`LokasiAwal`),
  KEY `fk_tRequestOrder_tLokasi2_idx` (`LokasiAkhir`),
  KEY `fk_tRequestOrder_tUser1_idx` (`IdUser`),
  KEY `fk_tRequestOrder_tKendaraan1_idx` (`IdKendaraan`),
  KEY `fk_tRequestOrder_tTenan1_idx` (`KodeTenan`),
  CONSTRAINT `fk_tRequestOrder_tKendaraan1` FOREIGN KEY (`IdKendaraan`) REFERENCES `tkendaraan` (`IdKendaraan`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tRequestOrder_tLokasi1` FOREIGN KEY (`LokasiAwal`) REFERENCES `tlokasi` (`idLokasi`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tRequestOrder_tLokasi2` FOREIGN KEY (`LokasiAkhir`) REFERENCES `tlokasi` (`idLokasi`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tRequestOrder_tTenan1` FOREIGN KEY (`KodeTenan`) REFERENCES `ttenan` (`KodeTenan`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_tRequestOrder_tUser1` FOREIGN KEY (`IdUser`) REFERENCES `tuser` (`IdUser`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `trequestorder`
--

LOCK TABLES `trequestorder` WRITE;
/*!40000 ALTER TABLE `trequestorder` DISABLE KEYS */;
INSERT INTO `trequestorder` VALUES ('01','01','GasRide','01','04','2026-01-11 23:34:33','Selesai',3.75,3745.8422978707,'01',NULL,NULL,NULL,''),('02','01','GasRide','06','11','2026-01-11 23:57:54','Selesai',3.5,10002.9424554944,'02',NULL,NULL,NULL,''),('03','01','GasRide','10','05','2026-01-12 14:52:44','Selesai',8.86,13861.9767918002,'01',NULL,NULL,NULL,''),('04','01','GasRide','04','05','2026-01-16 00:50:41','Selesai',5,5045,'02',NULL,NULL,NULL,''),('05','01','GasRide','01','01','2026-01-16 00:52:06','Diterima',0,0,'02',NULL,NULL,NULL,''),('06','01','GasRide','01','06','2026-01-16 21:48:05','Selesai',7,7203,'01',NULL,NULL,NULL,''),('07','01','GasRide','04','09','2026-01-16 21:49:57','Diterima',6,6970,'02',NULL,NULL,NULL,''),('08','01','GasRide','02','03','2026-01-16 21:54:40','Diterima',11,11277,'03',NULL,NULL,NULL,''),('09','01','GasRide','01','02','2026-01-16 22:03:05','Diterima',5,5188,'01',NULL,NULL,NULL,''),('10','01','GasRide','12','04','2026-01-16 22:49:02','Menunggu',1,1393,NULL,NULL,NULL,NULL,''),('11','05','GasRide','04','06','2026-01-16 22:49:51','Cancel',5,5078,'02',NULL,NULL,NULL,''),('12','05','GasRide','02','07','2026-01-16 23:45:16','Cancel',11,11703,NULL,NULL,NULL,NULL,''),('13','01','GasRide','01','08','2026-01-19 17:28:53','Selesai',15,35500,'01',NULL,NULL,NULL,''),('14','01','GasRide','01','02','2026-01-19 17:30:57','Menunggu',5,12000,NULL,NULL,NULL,NULL,''),('15','01','GasRide','01','03','2026-01-19 17:31:53','Cancel',6,19000,NULL,NULL,NULL,NULL,''),('16','01','GasRide','01','06','2026-01-20 13:30:04','Cancel',7,19500,NULL,NULL,NULL,NULL,''),('17','20','GasRide','01','04','2026-01-21 15:30:57','Selesai',3,9000,'01','GasMon',NULL,NULL,''),('18','01','GasRide','01','04','2026-01-20 20:45:29','Diterima',3,4000,'02','GasMon',NULL,NULL,''),('19','01','GasRide','01','04','2026-01-20 20:54:12','Menunggu',3,4000,NULL,'GasMon',0,0,''),('20','01','GasRide','01','04','2026-01-20 20:55:35','Diterima',3,4000,'02','GasMon',0,0,''),('21','01','GasRide','01','05','2026-01-20 20:58:17','Menunggu',6,7000,NULL,'GasMon',0,0,''),('22','01','GasRide','01','06','2026-01-20 20:58:58','Menunggu',7,8000,NULL,'GasMon',0,0,''),('23','01','GasRide','01','06','2026-01-20 20:58:58','Diterima',7,13000,'01','GasMon',0,1,''),('24','01','GasRide','01','04','2026-01-20 21:27:28','Cancel',3,4000,NULL,'GasMon',0,0,''),('25','01','GasRide','01','06','2026-01-20 21:28:38','Diterima',7,13000,'02','GasMon',0,1,''),('26','19','GasRide','01','07','2026-01-21 00:40:28','Selesai',6,12000,'02','GasMon',0,1,''),('27','19','GasRide','01','06','2026-01-21 00:43:56','Selesai',7,13000,'02','GasMon',0,1,''),('28','21','GasRide','01','12','2026-01-22 08:01:33','Cancel',4,5000,'02','Poin',0,0,''),('29','21','GasRide','01','07','2026-01-21 08:28:43','Selesai',6,7000,'02','GasMon',0,0,''),('30','21','GasRide','01','12','2026-01-21 08:39:46','Selesai',4,5000,'02','Poin',0,0,''),('31','21','GasRide','01','08','2026-01-21 08:46:50','Selesai',15,16000,'02','GasMon',0,0,''),('32','21','','03','01','2026-01-22 10:12:31','Selesai',6,26000,'02','GasMon',0,0,'03'),('33','21','','15','04','2026-01-22 10:16:40','Selesai',4,49000,'01','GasMon',0,0,'04');
/*!40000 ALTER TABLE `trequestorder` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tstatus`
--

DROP TABLE IF EXISTS `tstatus`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tstatus` (
  `KodeStatus` char(2) NOT NULL,
  `NamaStatus` varchar(45) DEFAULT NULL,
  PRIMARY KEY (`KodeStatus`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tstatus`
--

LOCK TABLES `tstatus` WRITE;
/*!40000 ALTER TABLE `tstatus` DISABLE KEYS */;
INSERT INTO `tstatus` VALUES ('01','User'),('02','Driver'),('03','Tenan'),('04','Admin');
/*!40000 ALTER TABLE `tstatus` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `ttenan`
--

DROP TABLE IF EXISTS `ttenan`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `ttenan` (
  `KodeTenan` varchar(4) NOT NULL,
  `NamaTenan` varchar(45) DEFAULT NULL,
  `RatingTenan` double DEFAULT NULL,
  `IdLokasi` varchar(2) NOT NULL,
  PRIMARY KEY (`KodeTenan`),
  KEY `fk_tTenan_tLokasi1_idx` (`IdLokasi`),
  CONSTRAINT `fk_tTenan_tLokasi1` FOREIGN KEY (`IdLokasi`) REFERENCES `tlokasi` (`idLokasi`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `ttenan`
--

LOCK TABLES `ttenan` WRITE;
/*!40000 ALTER TABLE `ttenan` DISABLE KEYS */;
INSERT INTO `ttenan` VALUES ('01','Waroeng Padang Jaya',4.8,'13'),('02','Kopi Kenangan Mantan',4.5,'01'),('03','Bakso Solo Pak Di',4.2,'03'),('04','Sushi Tei Surabaya',4.9,'15'),('05','Ayam Bakar Primarasa',4.6,'14');
/*!40000 ALTER TABLE `ttenan` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `tuser`
--

DROP TABLE IF EXISTS `tuser`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `tuser` (
  `IdUser` varchar(2) NOT NULL,
  `Nama` varchar(45) DEFAULT NULL,
  `TglLahir` datetime DEFAULT NULL,
  `Alamat` varchar(100) DEFAULT NULL,
  `Email` varchar(45) DEFAULT NULL,
  `Gender` enum('Pria','Wanita') DEFAULT NULL,
  `NomorTelp` varchar(100) DEFAULT NULL,
  `Username` varchar(30) DEFAULT NULL,
  `Password` varchar(512) DEFAULT NULL,
  `Poin` int(11) DEFAULT NULL,
  `Saldo` double DEFAULT NULL,
  `KodeStatus` char(2) NOT NULL,
  PRIMARY KEY (`IdUser`,`KodeStatus`),
  UNIQUE KEY `Email_UNIQUE` (`Email`),
  KEY `fk_tUser_tJabatan1_idx` (`KodeStatus`),
  CONSTRAINT `fk_tUser_tJabatan1` FOREIGN KEY (`KodeStatus`) REFERENCES `tstatus` (`KodeStatus`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8 COLLATE=utf8_general_ci;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `tuser`
--

LOCK TABLES `tuser` WRITE;
/*!40000 ALTER TABLE `tuser` DISABLE KEYS */;
INSERT INTO `tuser` VALUES ('01','valent','2006-02-18 00:00:00','istana mentari c1/10','valent123@gmail.com','Pria','2147483647','valent','123',0,14500,'01'),('02','han','2006-10-20 00:00:00','citra garden','han123@gmail.com','Wanita','214748364','han','123',0,9800,'02'),('03','dennis','2005-12-29 00:00:00','istana mentari','dennis123@gmail.com','Wanita','21474836','dennis','123',0,0,'03'),('04','albert','2001-09-17 00:00:00','istana mentari c1','albert123@gmail.com','Pria','214748','albert','123',0,0,'04'),('05','budi','2026-01-05 00:00:00','ll','koakowa','Pria','98898','budi','123',0,0,'01'),('06','NGENTOT','2026-01-05 00:00:00','NGENTOT','NEGNTOT','Wanita','8946782','NGENTOT','123',0,0,'01'),('10','josee','2026-01-08 00:00:00','aowko','akwk','Wanita','98584','josee','123',0,0,'01'),('11','akookaw','2026-01-08 00:00:00','oakowka','aokokw','Pria','838383','valentin','123',0,0,'01'),('12','valentino','2026-01-08 00:00:00','akowkoa','oakowka','Pria','8956373','valentin','123',0,0,'01'),('13','amoawm','2026-01-08 00:00:00','aokow','okaowk','Pria','293898','jolem','123',0,0,'01'),('14','valentt','2026-01-08 00:00:00','aokwo','aokwoak','Pria','8938','valentt','123',0,0,'01'),('16','aokowka','2026-01-11 00:00:00','aokwoak','koakwo','Wanita','98989898','valentt','123',0,0,'01'),('17','jovi','2026-01-11 00:00:00','aokokw','jovi123@gmail.com','Wanita','8728172','jovi','123',0,5200,'02'),('18','hann','2026-01-12 00:00:00','awa','awa','Pria','343434','hann','123',0,0,'02'),('19','alberto','2026-01-20 00:00:00','okaokwaooakw','akowkokawokaw','Wanita','0895367708885','alberto','123',0,37000,'01'),('20','valentinooo','2026-01-20 00:00:00','oawoaowkwaokawkawok','akwokawokawokwa','Pria','0895367708884','valen','123',0,991000,'01'),('21','Juan','2026-01-21 00:00:00','KAOKOWK','KAOKAKWOKAWK','Wanita','081330345857','juan','123',90000,871000,'01'),('22','akwokowakowk','2026-01-21 00:00:00','kaokwowokwaok','kaokwoakoakokaw','Wanita','9989898','Valent','123',0,0,'01'),('23','KOAOKWOKAW','2026-01-21 00:00:00','AOWKOAKWOAWKOKW','KQWOKAOWKAW','Wanita','0895399238','Albertoo','123',0,0,'03'),('24','Han Ganteng','2026-01-21 00:00:00','laplwplawplwpalw','laplapwlpawl','Pria','9389823','Han Ganteng','123',0,0,'02'),('25','Hannn','2026-01-21 00:00:00','aowaokokwaK','OKAOKWOKAKO','Pria','98989819','Hannn','123',0,0,'02'),('26','aokoawkK','2026-01-21 00:00:00','AOAWKOWKOAWKKO','kaowkoakwoakwakw','Wanita','082012','kontol','123',0,0,'02'),('27','aokoawkkaw','2026-01-21 00:00:00','OAKOWKOAWKOAWK','KAOKWOAKWOKAWOKAW','Pria','9829819','KONTOLL','123',0,0,'02'),('28','OAKOKAOKWOAKW','2026-01-21 00:00:00','KAOKWOAKW','KOAKOWKAOWKWAOOAWK','Wanita','10292109','Hannnn','123',0,0,'02'),('29','AOKOAKOWWK','2026-01-21 00:00:00','OWKAAAAAAAA','AOWKOAWKAKWOK','Wanita','01281212','Pelik','123',0,0,'02'),('30','okwoaowkawokoawkawok','2026-01-22 00:00:00','koawkoawkawokawko','koskakoakwoawoawkwko','Wanita','12121212','Pelikk','123',0,0,'02'),('31','oakoawkokaw','2026-01-01 00:00:00','kawkkawoawkoawok','kaowakoawokawkoaw','Pria','1212122','Kont','123',0,0,'02'),('32','OKAWOKWAOKOAWK','2026-01-22 00:00:00','KAOWKOAKWOAKO','AKOAWKOAWOKAW','Pria','21211212','Vivi','123',0,0,'02'),('33','aokwakokawk','2026-01-22 00:00:00','kaokwoawo','kqwokwqoqkwowkq','Wanita','10290921','Felik','123',0,0,'02'),('34','KAOKWAAKOW','2026-01-22 00:00:00','OKWOAOAOWKA','OKAOKAWKOW','Wanita','12122','Felikk','123',0,0,'02'),('35','AOKWOAKAWO','2026-01-22 00:00:00','KWOKWOKWAOAK','KWOAKWOKW','Wanita','102912','Hannnn','123',0,0,'02'),('36','AWAOKOAWOAWAKWO','2026-01-22 00:00:00','AKOKOWAKWAOKAWK','AKOAWKKWAOOKAW','Wanita','1212','Vivii','123',0,0,'02'),('37','AKWOKWKAAWOK','2026-01-22 00:00:00','AOWOKAWKOAWKOWAK','AOKWKOWOKKWAOKOWAK','Pria','21212','Valentinooooo','123',0,0,'02'),('38','aplwplaw','2026-01-22 00:00:00','alpawlwpalaw','lpapawplwapwa','Pria','12112','hannnn','123',0,0,'02'),('39','AWOKAOWKAWOKAOK','2026-01-22 00:00:00','AOKWAOKOAWKOAWKOAKKAWO','KOAKOWAKAOWKOAWKOAW','Pria','1213312','Viviii','123',0,0,'02'),('40','aokwokaokawokawko','2026-01-22 00:00:00','kaokwkoawoawkokaw','koaaowkakokwakawo','Pria','12313','Clint','123',0,0,'02'),('41','AOKALPAWKAWOK','2026-01-22 00:00:00','AOKKOWAKOWAKAOW','AKOWAOKKAWOKAOW','Wanita','19291298','Bucin','123',0,0,'03'),('42','KAOKAWOKAAOKW','2026-01-22 00:00:00','KKOWAKKOAWOKAWKO','AKOKAOAOWKKAWAW','Wanita','1289182','Rena','123',0,0,'03'),('43','aokawokawokawokokaw','2026-01-22 00:00:00','akowoakaowkawok','okakoawkawkkoawkawokowa','Pria','1029091290','Poo','123',0,0,'03'),('44','POL','2026-01-22 00:00:00','POL','POLP','Wanita','10109290','Pol','123',0,0,'03'),('45','AOKWOKAWOKAWK','2026-01-22 00:00:00','AOKWAOKKAWOKAOW','KAOKOAWKOWAOKW','Pria','12121','2112','123',0,0,'03'),('46','AWA','2026-01-22 00:00:00','AWA','AWAAWA','Pria','123','AWA','123',0,0,'03'),('47','Awa','2026-01-22 00:00:00','awawa','awawa','Pria','1929188912','Ganteng','123',0,0,'03'),('48','Qwe','2026-01-22 00:00:00','QWE','QWE','Pria','12234','QWE','123',0,0,'03'),('49','APOL','2026-01-22 00:00:00','APOL','APOL','Pria','1231213','APOL','123',0,0,'03'),('50','aw','2026-01-22 00:00:00','wa','aw','Pria','1234532','aw','123',0,0,'03'),('51','awa','2026-01-22 00:00:00','awawawawaw','awawawa','Pria','1212121211','asd','123',0,0,'03'),('52','akowkoawk','2026-01-22 00:00:00','akoaokkowa','koakowkoak','Wanita','12','123','123',0,0,'03');
/*!40000 ALTER TABLE `tuser` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2026-01-22 10:24:00
