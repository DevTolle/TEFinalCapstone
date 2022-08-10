<template>
  <div class="home">
    <h1>Home</h1>
    <p>Welcome to QuizThing!</p>
    <deck-list v-if="$store.state.token" />

  </div>
</template>

<script>
import DeckList from '../components/DeckList.vue'
export default {
  name: "home",
  components: {
    DeckList
  },
};
</script>
<style>
</style>
