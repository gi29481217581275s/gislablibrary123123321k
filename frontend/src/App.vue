<script setup>
import AppHeader from './components/AppHeader.vue'
</script>

<template>
  <main class="app">
    <AppHeader />
    <router-view />
  </main>
</template>

<style scoped>
.app { max-width: 800px; margin: 0 auto; padding: 16px; font-family: system-ui, sans-serif; }
</style>