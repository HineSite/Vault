# Vault
This is a simple offline password vault written in c#. It uses AES256 for the encryption and PBKDF2 for the key derivation. It is designed to store usernames and passwords for websites, along with notes and security questions.

The encrypted data is stored in an xml file that includes additional necessary information such as the encryption type, the initialization vector, and the version of the vault used to create it.

I did my best to make this safe and secure, following best practices, but you should absolutely not use this. There are simply better options that have actually been vetted by real security experts.

Uploading some of my old projects that were made before I used GitHub. Based on the timestamps, this project was written in or around June of 2015.
