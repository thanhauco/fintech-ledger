#!/bin/bash
kubectl delete pod -l app=ledger-api --grace-period=0 --force