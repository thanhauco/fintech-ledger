import { createRouter, createWebHistory } from 'vue-router';
import AccountList from './components/AccountList.vue';

const routes = [
  { path: '/', component: AccountList }
];

export default createRouter({
  history: createWebHistory(),
  routes
});