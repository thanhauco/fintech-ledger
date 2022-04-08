<template>
  <table>
    <tr v-for="tx in transactions" :key="tx.id">
      <td>{{ tx.date }}</td>
      <td>{{ tx.amount }}</td>
      <td>{{ tx.description }}</td>
    </tr>
  </table>
</template>