# Release Notes

[//]: # (## Unreleased)

### X.X.X.X (YYYY-MM-DD)
###### Dipendenze: TSM 1.0.24.0
___

### 3.0.126.0 (2024-01-22)
###### Dipendenze: TSM 1.0.24.0
- [Fixed] Fiorentini HM: ripristino del Totalizzatore Vb presente nella trace Qb_h 

### 3.0.125.0 (2024-01-22)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Logo aziendale
- [Fixed] Risorse in lingua inglese

### 3.0.124.0 (2023-10-05)
###### Dipendenze: TSM 1.0.24.0
___

- [Added] Internal Release

### 3.0.123.0 (2023-09-19)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Aumentata dimensione colonna VALPARAM in tabella tblCFGNEG (max value)

### 3.0.122.0 (2023-09-07)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Aggiornamento FW Fiorentini 169: modificata segmentazione pacchetti per versioni firmware 303/902 e superiori

### 3.0.121.0 (2023-07-31)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Aggiornamento FW Fiorentini GSM: modificata segmentazione pacchetti per versioni firmware 303/802 e superiori
- [Changed] Aggiornamento FW Fiorentini NBIoT: modificata segmentazione pacchetti per versioni firmware 303/1004 e superiori

### 3.0.120.0 (2023-06-14)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Aumentata dimensione colonna CodOp in tabella tblOPE (max value)

### 3.0.119.0 (2022-07-06)
###### Dipendenze: TSM 1.0.24.0
___

- [Changed] Aggiornamento FW Fiorentini RSE 169: rimossa lettura FC IM in operazioni con profilo MG 

### 3.0.118.0 (2022-06-30)
###### Dipendenze: TSM 1.0.24.0
___

- [Fixed] Impostazione "Execution Time" scheduler valvola (apertura e chiusura) calcolato come 01/01 dell'anno del clock del dispositivo (se non rilevato default 2022)
- [Fixed] Test di comunicazione: rimossi dati meter NBIoT da esito test di comunicazione GSM

### 3.0.117.0 (2022-02-22)
###### Dipendenze: TSM 1.0.24.0
___

- [Added] TSM wrapper 1.0.24.0 con fix su trasferimento a blocchi per aggiornamento fw Fiorentini RSE NBIoT

### 3.0.116.0 (2022-02-09)
###### Dipendenze: TSM 1.0.20.6
___

- [Added] Procedura di aggiornamento FW: aggiunta funzionalità di download chiave da server in caso di modalità "Gestore"
- [Added] Aggiunta specifica procedura di aggiornamento FW Fiorentini RSE NBIoT 
- [Added] Diagnostica corrente in dispositivi con protocollo DLMS UNITS: aggiunta visualizzazione dei bit 13 e 14

### 3.0.115.0 (2021-11-23)
###### Dipendenze: ND
___

- [Added] Fiorentini NBIoT: aggiunto dettaglio esito al termine del test di comunicazione come da dizionario custom del costruttore
- [Fixed] Colore di background in diagnostica per "Network Attach Error"
- [Changed] DLMS UNITS : rinominato flag di gestione valvola PGV (abilitazione chiusura in giorno festivo)

### 3.0.114.0 (2021-11-17)
###### Dipendenze: ND
___

- [Added] Fiorentini NBIoT e Siconia NBIoT: aggiunte i "Dati di Monitoraggio del canale di comunicazione" al termine dell'esito del test di comunicazione
- [Added] Fiorentini NBIoT e Siconia NBIoT: aggiunte le informazioni LTE ECL/RSRP/RSRQ nella sezione "Moduli radio" della schermata "Dispositivo"
- [Added] Fiorentini NBIoT e Siconia NBIoT: aggiunte le informazioni Stato modem/Connessione alla rete/Stato orfano/Strategia/Sessione di comunicazione e la sezione "Stato della rete" nella schermata "Dispositivo"
- [Changed] Fiorentini NBIoT e Siconia NBIoT: rimosso segnale GSM ultima comunicazione dalla schermata "Dispositivo"
- [Added] Fiorentini NBIoT e Siconia NBIoT: aggiunti i parametri di configurazione per l'esecuzione del test di comunicazione

### 3.0.113.0 (2021-09-08)
###### Dipendenze: ND
___

- [Added] Fiorentini NBIoT Gen 3: aggiunta configurazione completa Push scheduler (execution time)/Push setup (random. start interval) 1-2-4 e Push scheduler/Push setup 3 con strategia di default
- [Added] Siconia NBIoT: aggiunta configurazione completa Push scheduler (execution time)/Push setup (random. start interval) 1-2-4 e Push scheduler/Push setup 3 con strategia di default

### 3.0.112.0 (2021-07-21)
###### Dipendenze: ND
___

- [Added] Fiorentini NBIoT Gen 2 e 3: aggiunta scrittura Push setup 2/3/4 per riferimenti SAC (stessi di Push setup 1)
- [Added] Siconia NBIoT: aggiunta scrittura Push setup 2/3/4 per riferimenti SAC (stessi di Push setup 1)
- [Added] Rilascio modello Siconia EVO NBIoT

### 3.0.111.0 (2021-06-11)
###### Dipendenze: ND
___

- [Fixed] Fixata gestione APN Fiorentini NBIoT


### 3.0.110.0 (2021-06-08)
###### Dipendenze: ND
___

- [Fixed] Fixata gestione PIN Fiorentini NBIoT
-
### 3.1.0.109 (2021-06-04)
###### Dipendenze: ND
___

- [Added] Aggiunta supporto per TLS 1.2 senza migrazione di framework (presuppone che nella macchina sia installato il .NET 4.5)
- [Added] Gestione Push scheduler 2
- [Added] Gestione Push scheduler 1 e 2 in Fiorentini NBIoT (stesso orario di risveglio con frequenza giornaliera)
- [Added] Integrazione Siconia EVO NBIoT

### 3.0.108.0 (2021-02-03)
- [Added] Abilitazione download Trace orarie P e T in modelli Fiorentini Explorer Plus/Mini/Zero

### 3.0.107.0 (2021-02-02)
- [Added] Supporto lingua uzbeka
- [Fixed] Export csv di modelli CTR
