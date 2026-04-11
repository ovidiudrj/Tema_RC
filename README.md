# ⭕ Token Ring Protocol Simulation

A console-based application built in **C#** that simulates a logical ring network consisting of 10 nodes. This project implements the **Token Ring** medium access control protocol (Data Link Layer) and demonstrates bit-level error detection using the **CRC (Cyclic Redundancy Check)** algorithm.

It was specifically designed to showcase concepts like concurrent programming, thread synchronization, and deep bitwise operations.

### ✨ Key Features

* 🔄 **Concurrent Ring Topology:** All 10 nodes run simultaneously using asynchronous `Task`s. Inter-node communication and frame transfers are safely handled via thread-safe queues (`BlockingCollection`), ensuring smooth execution without deadlocks.
* 🎫 **Token Passing Mechanism:** Implements the complete data transmission cycle. Nodes can only transmit data if they capture an idle Token. The destination node processes the payload and sets the appropriate acknowledgment flags (ACK/NACK).
* 🛡️ **CRC Error Detection:** Features a *from-scratch* implementation of polynomial division (using XOR operations) with the `1011` generator polynomial to calculate and verify the Frame Check Sequence (FCS) at the bit level.
* ⚡ **Noise Simulation:** The system can randomly alter a bit (bit-flipping) on a specific network link to simulate physical interference, successfully demonstrating the rejection of corrupted packets at the destination.
