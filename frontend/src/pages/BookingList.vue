<script setup>
import { items } from '../bookingsStore.js'
import BookingTable from '../components/BookingTable.vue'
</script>

<template>
  <section class="screen">
    <h2>Мои брони</h2>
    <BookingTable :items="items" />
  </section>
</template>

<style scoped>
.screen h2 { font-size: 1.1rem; }
</style>