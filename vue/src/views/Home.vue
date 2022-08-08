<template>
  <div class="home">
    <h1>Home</h1>
    <p>Welcome to QuizThing!</p>
    <view-card />
  </div>
</template>

<script>
import viewCard from '../components/viewCard.vue';

export default {
  name: "home",
  components: { viewCard },
};
</script>
