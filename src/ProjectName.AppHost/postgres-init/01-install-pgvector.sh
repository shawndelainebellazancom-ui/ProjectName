#!/bin/bash
set -e

echo "Installing pgvector extension..."

# Update package lists
apt-get update

# Install build dependencies
apt-get install -y \
    postgresql-server-dev-${PG_MAJOR} \
    build-essential \
    git \
    ca-certificates

# Clone and install pgvector
cd /tmp
git clone --branch v0.7.4 https://github.com/pgvector/pgvector.git
cd pgvector
make
make install

# Clean up
cd /
rm -rf /tmp/pgvector
apt-get remove -y build-essential git
apt-get autoremove -y
apt-get clean
rm -rf /var/lib/apt/lists/*

echo "✅ pgvector installed successfully"