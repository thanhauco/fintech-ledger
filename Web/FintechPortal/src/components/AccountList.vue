<template>
  <div class="account-list">
    <div v-for="account in accounts" :key="account.id">
      <h3>{{ account.id }}</h3>
      <p>Balance: {{ account.balance }} {{ account.currency }}</p>
    </div>
  </div>
</template>

<script>
import api from '../services/api';
export default {
  data() { return { accounts: [] } },
  async created() {
    const response = await api.get('/accounts');
    this.accounts = response.data;
  }
}
</script>